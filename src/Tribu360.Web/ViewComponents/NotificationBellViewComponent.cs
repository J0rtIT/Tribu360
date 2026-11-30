using Microsoft.AspNetCore.Mvc;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.ViewComponents;

/// <summary>Campana de la barra con el número de avisos sin leer del usuario actual.</summary>
public class NotificationBellViewComponent(NotificationService notifications) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var unread = User.Identity?.IsAuthenticated == true
            ? await notifications.UnreadCountAsync(HttpContext.User.Id(), HttpContext.RequestAborted)
            : 0;
        return View(unread);
    }
}
