using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Tribu360.Web.Infrastructure;

/// <summary>Base de las páginas con mensajes de confirmación entre redirecciones (patrón PRG).</summary>
public abstract class AppPageModel : PageModel
{
    [TempData] public string? FlashMessage { get; set; }
    [TempData] public bool FlashOk { get; set; }

    protected void Flash(string message, bool ok = true)
    {
        FlashMessage = message;
        FlashOk = ok;
    }

    protected string UserId => User.Id();
}
