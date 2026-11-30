using Microsoft.AspNetCore.Mvc;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages;

public class NotificacionesModel(NotificationService notifications) : AppPageModel
{
    public List<Notification> Items { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct) => Items = await notifications.ListAsync(UserId, ct: ct);

    /// <summary>Marca el aviso como leído y lleva a su enlace, que siempre es una ruta local.</summary>
    public async Task<IActionResult> OnPostOpenAsync(int id, CancellationToken ct)
    {
        var n = await notifications.MarkReadAsync(UserId, id, ct);
        if (n is null) return NotFound();
        return n.Link is { } link && Url.IsLocalUrl(link) ? LocalRedirect(link) : RedirectToPage();
    }

    public async Task<IActionResult> OnPostAllAsync(CancellationToken ct)
    {
        var count = await notifications.MarkAllReadAsync(UserId, ct);
        Flash(count == 0 ? "No tenías avisos sin leer." : $"{count} aviso(s) marcados como leídos.");
        return RedirectToPage();
    }
}
