using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class AtletasAltaModel(AppDbContext db, AthleteOnboardingService onboarding, IEmailSender email, IBusinessClock clock) : AppPageModel
{
    public class InputModel
    {
        [Required(ErrorMessage = "Escribe el nombre."), StringLength(120, MinimumLength = 3), Display(Name = "Nombre y apellido")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Escribe el correo."), EmailAddress(ErrorMessage = "Correo no válido."), Display(Name = "Correo")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Teléfono no válido."), StringLength(30), Display(Name = "Teléfono")]
        public string? Phone { get; set; }

        [Display(Name = "Fecha de nacimiento")] public DateOnly? BirthDate { get; set; }
        [Display(Name = "Plan")] public string? PlanKey { get; set; }
        [Display(Name = "Solvente hasta")] public DateOnly? PaidThrough { get; set; }
        [Display(Name = "Enviar invitación para crear contraseña")] public bool SendInvite { get; set; } = true;
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<MembershipPlan> Plans { get; private set; } = [];
    public bool EmailEnabled => email.IsConfigured;
    public int LinkDays => onboarding.LinkValidDays;
    public string? CreatedName { get; private set; }
    public AccessLink? Access { get; private set; }
    public ImportReport? Report { get; private set; }

    public async Task OnGetAsync(CancellationToken ct) => await LoadAsync(ct);

    public async Task<IActionResult> OnPostCrearAsync(CancellationToken ct)
    {
        if (Input.PaidThrough is not null && string.IsNullOrWhiteSpace(Input.PlanKey))
            ModelState.AddModelError("Input.PlanKey", "Elige el plan para registrar la solvencia.");
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        var created = await onboarding.CreateAsync(new AthleteDraft(Input.FullName, Input.Email, Input.Phone, Input.PlanKey, Input.PaidThrough, Input.BirthDate), ct);
        if (!created.Succeeded)
        {
            ModelState.AddModelError(string.Empty, created.Error!);
            await LoadAsync(ct);
            return Page();
        }

        CreatedName = created.Value!.FullName;
        if (Input.SendInvite) Access = await onboarding.DeliverAccessLinkAsync(created.Value, this.PasswordLinks(), invitation: true, ct);
        NoStore();
        ModelState.Clear();
        Input = new InputModel();
        await LoadAsync(ct);
        return Page();
    }

    public async Task<IActionResult> OnPostImportarAsync(IFormFile? archivo, bool sendInvites, CancellationToken ct)
    {
        ModelState.Clear();
        string? error = archivo switch
        {
            null or { Length: 0 } => "Elige un archivo CSV.",
            { Length: > AthleteCsv.MaxBytes } => "El archivo supera 1 MB.",
            _ when !new[] { ".csv", ".txt" }.Contains(Path.GetExtension(archivo.FileName).ToLowerInvariant()) => "El archivo debe ser .csv.",
            _ => null
        };
        if (error is not null) { Report = new ImportReport([], error); await LoadAsync(ct); return Page(); }

        Report = await onboarding.ImportAsync(await ReadTextAsync(archivo!, ct), this.PasswordLinks(), sendInvites, ct);
        NoStore();
        await LoadAsync(ct);
        return Page();
    }

    public async Task<IActionResult> OnGetPlantillaAsync(CancellationToken ct)
    {
        var key = await db.MembershipPlans.Where(p => p.IsActive).OrderBy(p => p.MonthlyFee).Select(p => p.Key).FirstOrDefaultAsync(ct) ?? "basico";
        return File(AthleteCsv.Template(key), "text/csv; charset=utf-8", "plantilla-atletas.csv");
    }

    /// <summary>Excel en español guarda el CSV en Windows-1252; si no es UTF-8 válido se lee como Latin-1.</summary>
    private static async Task<string> ReadTextAsync(IFormFile file, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, ct);
        var bytes = ms.ToArray();
        try { return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes); }
        catch (DecoderFallbackException) { return Encoding.Latin1.GetString(bytes); }
    }

    /// <summary>La respuesta puede incluir enlaces de acceso: que el navegador no la guarde.</summary>
    private void NoStore() => Response.Headers.CacheControl = "no-store";

    private async Task LoadAsync(CancellationToken ct)
    {
        Plans = await db.MembershipPlans.AsNoTracking().Where(p => p.IsActive).OrderBy(p => p.MonthlyFee).ToListAsync(ct);
        if (Input.PaidThrough is null && Request.Method == "GET") Input.PaidThrough = clock.Today.AddMonths(1);
    }
}
