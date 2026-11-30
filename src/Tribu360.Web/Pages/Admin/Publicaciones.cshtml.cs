using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class PublicacionesModel(AppDbContext db, IBusinessClock clock) : AppPageModel
{
    public class InputModel
    {
        public PostKind Kind { get; set; } = PostKind.Noticia;
        [Required(ErrorMessage = "Escribe un título."), StringLength(120)] public string Title { get; set; } = "";
        [Required(ErrorMessage = "Escribe un resumen."), StringLength(280)] public string Summary { get; set; } = "";
        [StringLength(4000)] public string? Body { get; set; }
        public DateTime? EventDate { get; set; }
        [StringLength(120)] public string? Location { get; set; }
        public bool IsPinned { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Post> Items { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct) => await LoadAsync(ct);

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (Input.Kind == PostKind.Evento && Input.EventDate is null)
            ModelState.AddModelError("Input.EventDate", "Un evento necesita fecha.");
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        db.Posts.Add(new Post
        {
            Kind = Input.Kind, Title = Input.Title.Trim(), Summary = Input.Summary.Trim(),
            Body = string.IsNullOrWhiteSpace(Input.Body) ? null : Input.Body.Trim(),
            EventDate = Input.EventDate, Location = Input.Location?.Trim(), PublishedAt = clock.Now, IsPinned = Input.IsPinned
        });
        await db.SaveChangesAsync(ct);
        Flash("Publicación creada.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleAsync(int id, CancellationToken ct)
    {
        var p = await db.Posts.FindAsync([id], ct);
        if (p is null) return NotFound();
        p.IsPublished = !p.IsPublished;
        await db.SaveChangesAsync(ct);
        Flash(p.IsPublished ? "Publicación visible." : "Publicación oculta.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostPinAsync(int id, CancellationToken ct)
    {
        var p = await db.Posts.FindAsync([id], ct);
        if (p is null) return NotFound();
        p.IsPinned = !p.IsPinned;
        await db.SaveChangesAsync(ct);
        Flash(p.IsPinned ? "Publicación fijada arriba." : "Publicación desfijada.");
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken ct) =>
        Items = await db.Posts.AsNoTracking().OrderByDescending(p => p.PublishedAt).Take(50).ToListAsync(ct);
}
