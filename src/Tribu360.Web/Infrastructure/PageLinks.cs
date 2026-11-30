using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tribu360.Web.Services;

namespace Tribu360.Web.Infrastructure;

public static class PageLinks
{
    /// <summary>Enlaces absolutos a /Cuenta/Restablecer con el host de la petición actual.</summary>
    public static PasswordLinkBuilder PasswordLinks(this PageModel page) =>
        (email, code) => page.Url.Page("/Cuenta/Restablecer", pageHandler: null, values: new { email, code }, protocol: page.Request.Scheme)!;
}
