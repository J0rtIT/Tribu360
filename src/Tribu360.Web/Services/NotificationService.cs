using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Services;

/// <summary>
/// Avisos dentro del portal. <see cref="Queue"/> solo agrega el aviso al contexto: se guarda en el mismo
/// SaveChanges que la operación que lo origina, así no existe un aviso de algo que no ocurrió ni al revés.
/// </summary>
public class NotificationService(AppDbContext db, IBusinessClock clock)
{
    public const int PageSize = 50;

    public void Queue(string userId, string title, string? body = null, string? link = null)
    {
        if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("Falta el destinatario del aviso.", nameof(userId));
        if (link is not null && (!link.StartsWith('/') || link.StartsWith("//") || link.Contains('\\')))
            throw new ArgumentException("El enlace del aviso debe ser una ruta local.", nameof(link));

        db.Notifications.Add(new Notification
        {
            UserId = userId,
            Title = Trim(title, 120)!,
            Body = Trim(body, 400),
            Link = link,
            CreatedAt = clock.Now
        });
    }

    public void Queue(IEnumerable<string> userIds, string title, string? body = null, string? link = null)
    {
        foreach (var id in userIds.Distinct()) Queue(id, title, body, link);
    }

    /// <summary>Encola el aviso para todos los usuarios activos con el rol indicado.</summary>
    public async Task QueueForRoleAsync(string role, string title, string? body = null, string? link = null, string? exceptUserId = null, CancellationToken ct = default)
    {
        var ids = await db.UsersInRole(role).Where(u => u.IsActive && u.Id != exceptUserId).Select(u => u.Id).ToListAsync(ct);
        Queue(ids, title, body, link);
    }

    /// <summary>Encola el aviso para todos los usuarios activos (atletas, entrenadores y administración).</summary>
    public async Task QueueForEveryoneAsync(string title, string? body = null, string? link = null, string? exceptUserId = null, CancellationToken ct = default)
    {
        var ids = await db.Users.Where(u => u.IsActive && u.Id != exceptUserId).Select(u => u.Id).ToListAsync(ct);
        Queue(ids, title, body, link);
    }

    public Task<int> UnreadCountAsync(string userId, CancellationToken ct = default) =>
        db.Notifications.CountAsync(n => n.UserId == userId && n.ReadAt == null, ct);

    public Task<List<Notification>> ListAsync(string userId, int take = PageSize, CancellationToken ct = default) =>
        db.Notifications.AsNoTracking().Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id).Take(take).ToListAsync(ct);

    /// <summary>Marca un aviso como leído y devuelve su enlace (o null si no es del usuario).</summary>
    public async Task<Notification?> MarkReadAsync(string userId, int id, CancellationToken ct = default)
    {
        var n = await db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);
        if (n is null) return null;
        if (n.ReadAt is null)
        {
            n.ReadAt = clock.Now;
            await db.SaveChangesAsync(ct);
        }
        return n;
    }

    public Task<int> MarkAllReadAsync(string userId, CancellationToken ct = default)
    {
        var now = clock.Now;
        return db.Notifications.Where(n => n.UserId == userId && n.ReadAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.ReadAt, now), ct);
    }

    private static string? Trim(string? text, int max)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        text = text.Trim();
        return text.Length <= max ? text : text[..(max - 1)] + "…";
    }
}
