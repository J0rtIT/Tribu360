using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages;

public class IndexModel(AppDbContext db, ExchangeRateService rates) : PageModel
{
    public RateQuote? Rate { get; private set; }
    public List<Post> Posts { get; private set; } = [];
    public List<MembershipPlan> Plans { get; private set; } = [];
    public int TrainerCount { get; private set; }
    public int ClassCount { get; private set; }

    public async Task OnGetAsync()
    {
        Posts = await db.Posts.AsNoTracking().Where(p => p.IsPublished && p.Kind != PostKind.Anuncio)
            .OrderByDescending(p => p.PublishedAt).Take(3).ToListAsync();
        Plans = await db.MembershipPlans.AsNoTracking().Where(p => p.IsActive).ToListAsync();
        Plans = Plans.OrderBy(p => p.MonthlyFee).ToList();
        Rate = await rates.GetCurrentAsync();
        TrainerCount = await db.Trainers.CountAsync(t => t.AcceptsBookings);
        ClassCount = await db.ClassSchedules.CountAsync(c => c.IsActive && c.Discipline.IsActive);
    }
}
