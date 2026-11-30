using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Infrastructure;

public static class AccountClaims
{
    /// <summary>Presente mientras el usuario tenga una contraseña temporal que debe cambiar.</summary>
    public const string MustChangePassword = "t360:cambiar_clave";

    /// <summary>Presente si la configuración le exige MFA y aún no lo activó.</summary>
    public const string MfaRequired = "t360:mfa_pendiente";
}

/// <summary>Agrega a la cookie de sesión las marcas de contraseña temporal y de MFA pendiente.</summary>
public sealed class AppClaimsPrincipalFactory(
    UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IOptions<IdentityOptions> options, IOptions<SecurityOptions> security)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(users, roles, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (user.MustChangePassword) identity.AddClaim(new Claim(AccountClaims.MustChangePassword, "1"));
        if (security.Value.RequireMfaForAdmins && !user.TwoFactorEnabled && await UserManager.IsInRoleAsync(user, Roles.Admin))
            identity.AddClaim(new Claim(AccountClaims.MfaRequired, "1"));
        return identity;
    }
}

/// <summary>
/// Con contraseña temporal, toda página lleva a /Cuenta/CambiarClave; con MFA pendiente, a /Cuenta/Seguridad.
/// Quedan libres esas páginas, salir y los archivos estáticos.
/// </summary>
public static class PasswordChangeEnforcement
{
    public const string ChangePath = "/Cuenta/CambiarClave";
    public const string SecurityPath = "/Cuenta/Seguridad";

    public static IApplicationBuilder UsePasswordChangeEnforcement(this IApplicationBuilder app) => app.Use(async (http, next) =>
    {
        var path = http.Request.Path;
        var free = Path.HasExtension(path.Value) || path.StartsWithSegments("/Cuenta/Salir", StringComparison.OrdinalIgnoreCase);
        if (!free && http.User.HasClaim(AccountClaims.MustChangePassword, "1") && !path.StartsWithSegments(ChangePath, StringComparison.OrdinalIgnoreCase))
        {
            http.Response.Redirect(ChangePath);
            return;
        }
        if (!free && !http.User.HasClaim(AccountClaims.MustChangePassword, "1") && http.User.HasClaim(AccountClaims.MfaRequired, "1")
            && !path.StartsWithSegments(SecurityPath, StringComparison.OrdinalIgnoreCase))
        {
            http.Response.Redirect(SecurityPath);
            return;
        }
        await next();
    });
}

/// <summary>Página de inicio según el rol, compartida por el ingreso y la verificación en dos pasos.</summary>
public static class AccountRedirects
{
    public static string HomeFor(IList<string> roles) =>
        roles.Contains(Roles.Admin) ? "/Admin/Index" : roles.Contains(Roles.Trainer) ? "/Entrenador/Index" : "/Atleta/Index";
}
