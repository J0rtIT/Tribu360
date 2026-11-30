using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

/// <summary>Arma la URL absoluta para crear o restablecer contraseña a partir del correo y el código.</summary>
public delegate string PasswordLinkBuilder(string email, string code);

public record ImportRowResult(int Line, string? Name, string? Email, bool Created, string Message, string? Link = null);

public record ImportReport(IReadOnlyList<ImportRowResult> Rows, string? Error)
{
    public int Created => Rows.Count(r => r.Created);
    public int Failed => Rows.Count(r => !r.Created);
}

/// <summary>Resultado de entregar un enlace de contraseña: si salió por correo, y el enlace para compartirlo a mano.</summary>
public record AccessLink(string Link, bool Emailed, string? EmailError);

/// <summary>
/// Alta de atletas por la administración: cuenta sin contraseña, rol de atleta y membresía en una sola transacción;
/// después, invitación por correo con un enlace para que el atleta cree su contraseña.
/// </summary>
public class AthleteOnboardingService(
    AppDbContext db,
    UserManager<ApplicationUser> users,
    IEmailSender email,
    IBusinessClock clock,
    IOptions<DataProtectionTokenProviderOptions> tokenOptions)
{
    public int LinkValidDays => Math.Max(1, (int)Math.Round(tokenOptions.Value.TokenLifespan.TotalDays));

    public async Task<Result<ApplicationUser>> CreateAsync(AthleteDraft draft, CancellationToken ct = default)
    {
        var name = draft.FullName?.Trim() ?? "";
        var mail = draft.Email?.Trim() ?? "";
        var phone = string.IsNullOrWhiteSpace(draft.Phone) ? null : draft.Phone.Trim();

        if (name.Length is < 3 or > 120) return Result<ApplicationUser>.Fail("El nombre debe tener entre 3 y 120 caracteres.");
        if (mail.Length == 0) return Result<ApplicationUser>.Fail("Falta el correo.");
        if (mail.Length > 256 || !new EmailAddressAttribute().IsValid(mail)) return Result<ApplicationUser>.Fail($"Correo «{mail}» no válido.");
        if (phone is { Length: > 30 } || (phone is not null && !new PhoneAttribute().IsValid(phone))) return Result<ApplicationUser>.Fail($"Teléfono «{phone}» no válido.");
        if (draft.BirthDate is { } b && (b > clock.Today || b < clock.Today.AddYears(-100))) return Result<ApplicationUser>.Fail("Fecha de nacimiento no válida.");

        MembershipPlan? plan = null;
        if (!string.IsNullOrWhiteSpace(draft.PlanKey))
        {
            var key = draft.PlanKey.Trim().ToLowerInvariant();
            plan = await db.MembershipPlans.AsNoTracking().FirstOrDefaultAsync(p => p.Key == key, ct);
            if (plan is not { IsActive: true }) return Result<ApplicationUser>.Fail($"El plan «{key}» no existe o no está activo.");
        }

        if (await users.FindByEmailAsync(mail) is not null) return Result<ApplicationUser>.Fail($"Ya existe una cuenta con el correo {mail}.");

        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

            var user = new ApplicationUser
            {
                UserName = mail, Email = mail, FullName = name, PhoneNumber = phone,
                JoinedOn = clock.Today, BirthDate = draft.BirthDate
            };
            var created = await users.CreateAsync(user);
            if (!created.Succeeded) return Result<ApplicationUser>.Fail(Describe(created));

            var role = await users.AddToRoleAsync(user, Roles.Athlete);
            if (!role.Succeeded) return Result<ApplicationUser>.Fail(Describe(role));

            if (plan is not null)
            {
                db.Memberships.Add(new Membership
                {
                    AthleteId = user.Id, MembershipPlanId = plan.Id, StartDate = clock.Today,
                    // Sin fecha, queda vencido hasta que concilie su primer pago.
                    PaidThrough = draft.PaidThrough ?? clock.Today.AddDays(-1)
                });
                await db.SaveChangesAsync(ct);
            }

            await tx.CommitAsync(ct);
            return Result<ApplicationUser>.Ok(user);
        });
    }

    /// <summary>
    /// Genera el enlace para crear o restablecer la contraseña y lo envía por correo si hay correo configurado.
    /// Devuelve siempre el enlace para que la administración pueda compartirlo por otra vía.
    /// </summary>
    public async Task<AccessLink> DeliverAccessLinkAsync(ApplicationUser user, PasswordLinkBuilder linkFor, bool invitation, CancellationToken ct = default)
    {
        var link = linkFor(user.Email!, await CreateCodeAsync(user));
        if (!email.IsConfigured) return new AccessLink(link, false, null);

        var (subject, html, text) = invitation
            ? AccountEmails.Invitation(user.FullName, link, LinkValidDays)
            : AccountEmails.Reset(user.FullName, link, LinkValidDays);
        var sent = await email.SendAsync(user.Email!, user.FullName, subject, html, text, ct);
        return new AccessLink(link, sent.Succeeded, sent.Error);
    }

    /// <summary>
    /// La administración restablece la contraseña de una cuenta que ya tiene una: el sistema genera una
    /// contraseña temporal, la envía por SMTP al correo del usuario y nunca la devuelve a quien la pidió.
    /// Cambio y envío van en la misma transacción: si el correo no sale, la contraseña anterior sigue vigente.
    /// El usuario debe cambiarla al ingresar y sus sesiones abiertas se cierran.
    /// </summary>
    public async Task<Result> ResetPasswordByAdminAsync(string userId, string loginUrl, CancellationToken ct = default)
    {
        if (!email.IsConfigured) return Result.Fail("Para restablecer contraseñas hay que configurar el correo SMTP (sección Email): la contraseña nueva solo se entrega en el buzón del usuario.");

        return await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            db.ChangeTracker.Clear();
            await using var tx = await db.Database.BeginTransactionAsync(ct);

            var user = await users.FindByIdAsync(userId);
            if (user is null) return Result.Fail("No encontramos esa cuenta.");
            if (!user.IsActive) return Result.Fail("Reactiva la cuenta antes de restablecer su contraseña.");
            if (string.IsNullOrEmpty(user.Email)) return Result.Fail("La cuenta no tiene correo.");

            var password = PasswordGenerator.Generate();
            var reset = await users.ResetPasswordAsync(user, await users.GeneratePasswordResetTokenAsync(user), password);
            if (!reset.Succeeded) return Result.Fail(Describe(reset));

            user.MustChangePassword = true;
            var updated = await users.UpdateAsync(user);
            if (!updated.Succeeded) return Result.Fail(Describe(updated));
            await users.ResetAccessFailedCountAsync(user);
            await users.SetLockoutEndDateAsync(user, null);

            var (subject, html, text) = AccountEmails.TemporaryPassword(user.FullName, password, loginUrl);
            var sent = await email.SendAsync(user.Email, user.FullName, subject, html, text, ct);
            if (!sent.Succeeded) return Result.Fail(sent.Error + " La contraseña no se cambió.");

            await tx.CommitAsync(ct);
            return Result.Ok();
        });
    }

    /// <summary>Crea las cuentas del CSV fila por fila; una fila con error no detiene las demás.</summary>
    public async Task<ImportReport> ImportAsync(string csv, PasswordLinkBuilder linkFor, bool sendInvitations, CancellationToken ct = default)
    {
        var parsed = AthleteCsv.Parse(csv);
        if (parsed.Error is not null) return new ImportReport([], parsed.Error);

        var results = new List<ImportRowResult>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in parsed.Rows)
        {
            if (row.Draft is null) { results.Add(new ImportRowResult(row.Line, null, null, false, row.Error!)); continue; }
            var d = row.Draft;
            if (!seen.Add(d.Email.Trim())) { results.Add(new ImportRowResult(row.Line, d.FullName, d.Email, false, "Correo repetido en el archivo.")); continue; }

            var created = await CreateAsync(d, ct);
            if (!created.Succeeded) { results.Add(new ImportRowResult(row.Line, d.FullName, d.Email, false, created.Error!)); continue; }

            if (!sendInvitations) { results.Add(new ImportRowResult(row.Line, d.FullName, d.Email, true, "Cuenta creada sin invitación.")); continue; }

            var access = await DeliverAccessLinkAsync(created.Value!, linkFor, invitation: true, ct);
            results.Add(new ImportRowResult(row.Line, d.FullName, d.Email, true,
                access.Emailed ? "Cuenta creada e invitación enviada." : access.EmailError ?? "Cuenta creada. Comparte el enlace de acceso.",
                access.Emailed ? null : access.Link));
        }
        return new ImportReport(results, null);
    }

    /// <summary>Código de restablecimiento de Identity codificado en Base64 URL para viajar en el enlace.</summary>
    public async Task<string> CreateCodeAsync(ApplicationUser user) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(await users.GeneratePasswordResetTokenAsync(user)));

    public static string? DecodeCode(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return null;
        try { return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)); }
        catch (FormatException) { return null; }
    }

    public static string Describe(IdentityResult result) => string.Join(" ", result.Errors.Select(e => e.Code switch
    {
        "DuplicateUserName" or "DuplicateEmail" => "Ya existe una cuenta con ese correo.",
        "InvalidEmail" or "InvalidUserName" => "Correo no válido.",
        "PasswordRequiresDigit" => "La contraseña debe tener al menos un número.",
        "PasswordRequiresUpper" => "La contraseña debe tener al menos una mayúscula.",
        "PasswordRequiresLower" => "La contraseña debe tener al menos una minúscula.",
        "PasswordTooShort" => "La contraseña es demasiado corta.",
        "InvalidToken" => "El enlace no es válido o ya venció. Pide uno nuevo.",
        _ => e.Description
    }).Distinct());
}
