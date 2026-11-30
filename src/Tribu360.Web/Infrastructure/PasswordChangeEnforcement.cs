using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Infrastructure;

public static class AccountClaims
{
    /// <summary>Presente mientras el usuario tenga una contraseña temporal que debe cambiar.</summary>
    public const string MustChangePassword = "t360:cambiar_clave";
}

/// <summary>Agrega a la cookie de sesión la marca de contraseña temporal.</summary>
public sealed class AppClaimsPrincipalFactory(UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(users, roles, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        if (user.MustChangePassword) identity.AddClaim(new Claim(AccountClaims.MustChangePassword, "1"));
        return identity;
    }
}

/// <summary>Con contraseña temporal, toda página lleva a /Cuenta/CambiarClave salvo esa página, salir y los archivos estáticos.</summary>
public static class PasswordChangeEnforcement
{
    public const string ChangePath = "/Cuenta/CambiarClave";

    public static IApplicationBuilder UsePasswordChangeEnforcement(this IApplicationBuilder app) => app.Use(async (http, next) =>
    {
        var path = http.Request.Path;
        if (http.User.HasClaim(AccountClaims.MustChangePassword, "1")
            && !path.StartsWithSegments(ChangePath, StringComparison.OrdinalIgnoreCase)
            && !path.StartsWithSegments("/Cuenta/Salir", StringComparison.OrdinalIgnoreCase)
            && !Path.HasExtension(path.Value))
        {
            http.Response.Redirect(ChangePath);
            return;
        }
        await next();
    });
}
