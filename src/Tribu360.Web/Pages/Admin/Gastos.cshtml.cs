using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class GastosModel(AppDbContext db, IBusinessClock clock) : AppPageModel
{
    public class InputModel
    {
        public ExpenseCategory Category { get; set; } = ExpenseCategory.Otros;
        [Required(ErrorMessage = "Describe el gasto."), StringLength(160)] public string Description { get; set; } = "";
        [Range(0.01, 1_000_000, ErrorMessage = "Monto no válido.")] public decimal Amount { get; set; }
        public Currency Currency { get; set; } = Currency.USD;
        [Required] public DateOnly Date { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Expense> Items { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken ct)
    {
        Input.Date = clock.Today;
        await LoadAsync(ct);
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (Input.Date > clock.Today) ModelState.AddModelError("Input.Date", "La fecha no puede ser futura.");
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        db.Expenses.Add(new Expense
        {
            Category = Input.Category, Description = Input.Description.Trim(), Amount = decimal.Round(Input.Amount, 2),
            Currency = Input.Currency, Date = Input.Date, RecordedById = UserId
        });
        await db.SaveChangesAsync(ct);
        Flash("Gasto registrado.");
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
    {
        var e = await db.Expenses.FindAsync([id], ct);
        if (e is null) return NotFound();
        db.Expenses.Remove(e);
        await db.SaveChangesAsync(ct);
        Flash("Gasto eliminado.");
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        var since = clock.Today.AddMonths(-3);
        Items = await db.Expenses.AsNoTracking().Where(e => e.Date >= since).OrderByDescending(e => e.Date).ThenByDescending(e => e.Id).ToListAsync(ct);
    }
}
