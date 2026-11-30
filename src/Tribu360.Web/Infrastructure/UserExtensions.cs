using System.Security.Claims;

namespace Tribu360.Web.Infrastructure;

public static class UserExtensions
{
    public static string Id(this ClaimsPrincipal user) =>
        user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("Usuario sin identificador.");
}
