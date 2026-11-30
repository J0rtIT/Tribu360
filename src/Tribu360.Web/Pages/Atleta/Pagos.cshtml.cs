using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tribu360.Web.Data;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Atleta;

public class PagosModel(AppDbContext db, FinanceService finance, ExchangeRateService rates, IBusinessClock clock) : AppPageModel
{
    public RateQuote? Rate { get; private set; }
    public class InputModel
    {
        [Required, Range(0.01, 100000, ErrorMessage = "Monto no válido."), Display(Name = "Monto")]
        public decimal Amount { get; set; }

        public Currency Currency { get; set; } = Currency.USD;
        public PaymentMethod Method { get; set; } = PaymentMethod.PagoMovil;
        public PaymentConcept Concept { get; set; } = PaymentConcept.Mensualidad;

        [StringLength(40), Display(Name = "Referencia")]
        public string? Reference { get; set; }

        [Required, Display(Name = "Fecha del pago")]
        public DateOnly PaidOn { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public List<Payment> History { get; private set; } = [];
    public AthleteAccount Account { get; private set; } = null!;

    public async Task OnGetAsync(CancellationToken ct)
    {
        Input.PaidOn = clock.Today;
        await LoadAsync(ct);
        if (Account.Membership is { } m) { Input.Amount = m.Plan.MonthlyFee; Input.Currency = m.Plan.Currency; }
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }

        var r = await finance.SubmitPaymentAsync(UserId,
            new PaymentInput(Input.Amount, Input.Currency, Input.Method, Input.Concept, Input.Reference, Input.PaidOn), ct);
        if (!r.Succeeded)
        {
            ModelState.AddModelError(string.Empty, r.Error!);
            await LoadAsync(ct);
            return Page();
        }

        Flash("Pago reportado. Recibirás un aviso en el portal cuando la administración lo revise.");
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        Account = await finance.GetAthleteAccountAsync(UserId, ct);
        Rate = await rates.GetCurrentAsync(ct);
        History = await db.Payments.AsNoTracking().Where(p => p.AthleteId == UserId)
            .OrderByDescending(p => p.CreatedAt).Take(30).ToListAsync(ct);
    }
}
