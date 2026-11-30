using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Tribu360.Web.Domain;
using Tribu360.Web.Infrastructure;
using Tribu360.Web.Services;

namespace Tribu360.Web.Pages.Admin;

public class TasaModel(ExchangeRateService rates, IBusinessClock clock) : AppPageModel
{
    public class InputModel
    {
        [Required] public DateOnly Date { get; set; }

        [Range(0.0001, 1_000_000, ErrorMessage = "Indica cuántos bolívares vale un dólar.")]
        public decimal VesPerUsd { get; set; }

        [StringLength(40)] public string? Source { get; set; }
    }

    [BindProperty] public InputModel Input { get; set; } = new();
    public RateQuote? Current { get; private set; }
    public List<ExchangeRate> History { get; private set; } = [];
    public ExchangeRateOptions Options => rates.Options;

    public async Task OnGetAsync(CancellationToken ct)
    {
        Input.Date = clock.Today;
        Input.Source = rates.Options.DefaultSource;
        await LoadAsync(ct);
        if (Current is not null) Input.VesPerUsd = Current.VesPerUsd;
    }

    public async Task<IActionResult> OnPostAsync(CancellationToken ct)
    {
        if (!ModelState.IsValid) { await LoadAsync(ct); return Page(); }
        var result = await rates.SetAsync(Input.Date, Input.VesPerUsd, Input.Source, UserId, ct);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            await LoadAsync(ct);
            return Page();
        }
        Flash($"Tasa del {Input.Date:dd/MM/yyyy} guardada: {result.Value!.VesPerUsd.ToString("N4", Display.Es)} Bs por dólar.");
        return RedirectToPage();
    }

    private async Task LoadAsync(CancellationToken ct)
    {
        Current = await rates.GetCurrentAsync(ct);
        History = await rates.GetHistoryAsync(30, ct);
    }
}
