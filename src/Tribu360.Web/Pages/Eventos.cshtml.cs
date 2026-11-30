using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;

namespace Tribu360.Web.Pages;

public class EventosModel(AppDbContext db) : PageModel
{
    public List<Post> Posts { get; private set; } = [];

    public async Task OnGetAsync() =>
        Posts = await db.Posts.AsNoTracking().Where(p => p.IsPublished && p.Kind != PostKind.Anuncio).OrderByDescending(p => p.PublishedAt).Take(30).ToListAsync();
}
