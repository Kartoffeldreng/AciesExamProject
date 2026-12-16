using AciesExamProject.Models;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AciesExamProject.Pages.PackagePlanPages;

public class WizardModel : PageModel
{
    private readonly IOrderService _orderService;
    private readonly ISettingsService _settingsService;
    private readonly IPalletService _palletService;
    private readonly IPackagePlanService _packagePlanService;

    public WizardModel(
        IOrderService orderService,
        ISettingsService settingsService,
        IPalletService palletService,
        IPackagePlanService packagePlanService)
    {
        _orderService = orderService;
        _settingsService = settingsService;
        _palletService = palletService;
        _packagePlanService = packagePlanService;
    }

    [BindProperty]
    public List<int> OrderIds { get; set; } = [];

    [BindProperty]
    public SettingsViewModel PlanSettings { get; set; } = new()
    {
        MaxLayers = 2,
        MaxSpaces = 5,
        MaxRotatableWeight = 100,
        MaxStackingHeight = 0,
        EndPlateAddition = 30,
        MaxElementStackingWeight = 40
    };

    public IList<Order> AvailableOrders { get; private set; } = [];
    public IList<Order> SelectedOrders { get; private set; } = [];
    public IList<Settings> SettingsOptions { get; private set; } = [];
    public IList<Pallet> ActivePallets { get; private set; } = [];
    public int Step { get; private set; } = 1;

    public async Task OnGetAsync(int? orderId)
    {
        if (orderId is > 0)
        {
            OrderIds = [orderId.Value];
        }

        await LoadDataAsync();
        SetDefaultSettings();

        if (orderId.HasValue && SelectedOrders.Count == 0)
        {
            Step = 1;
            ModelState.AddModelError(string.Empty,
                "Ordren er allerede pakket eller har ingen elementer. Vælg en anden ordre.");
        }
        else if (orderId.HasValue)
        {
            Step = 2;
        }
    }

    public async Task<IActionResult> OnPostContinueAsync()
    {
        OrderIds = OrderIds.Distinct().ToList();
        await LoadDataAsync();

        if (OrderIds.Count == 0)
        {
            ModelState.AddModelError(nameof(OrderIds), "Vælg mindst én ordre for at fortsætte.");
        }
        else if (SelectedOrders.Count != OrderIds.Count)
        {
            ModelState.AddModelError(string.Empty,
                "En eller flere valgte ordrer er ikke længere tilgængelige til pakning.");
        }

        if (ActivePallets.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Aktivér mindst én palle, før du fortsætter.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Step = 2;
        return Page();
    }

    public async Task<IActionResult> OnPostReviewAsync()
    {
        OrderIds = OrderIds.Distinct().ToList();
        await LoadDataAsync();
        Step = 2;

        if (OrderIds.Count == 0 || SelectedOrders.Count != OrderIds.Count)
        {
            ModelState.AddModelError(string.Empty, "De valgte ordrer er ikke længere tilgængelige. Gå tilbage og vælg ordrer igen.");
        }

        if (ActivePallets.Count == 0)
        {
            ModelState.AddModelError(string.Empty, "Aktivér mindst én palle, før du fortsætter.");
        }

        if (!TryValidateModel(PlanSettings, nameof(PlanSettings)) || !ModelState.IsValid)
        {
            return Page();
        }

        Step = 3;
        return Page();
    }

    public async Task<IActionResult> OnPostBackAsync()
    {
        OrderIds = OrderIds.Distinct().ToList();
        await LoadDataAsync();
        Step = 1;
        return Page();
    }

    public async Task<IActionResult> OnPostBackToSettingsAsync()
    {
        OrderIds = OrderIds.Distinct().ToList();
        await LoadDataAsync();
        Step = 2;
        return Page();
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        OrderIds = OrderIds.Distinct().ToList();
        await LoadDataAsync();
        Step = 3;

        if (OrderIds.Count == 0 || SelectedOrders.Count != OrderIds.Count)
        {
            ModelState.AddModelError(string.Empty,
                "De valgte ordrer er ikke længere tilgængelige. Gå tilbage og vælg ordrer igen.");
            return Page();
        }

        if (!TryValidateModel(PlanSettings, nameof(PlanSettings)) || !ModelState.IsValid)
            return Page();

        try
        {
            var result = await _packagePlanService.GenerateAndSavePlan(
                OrderIds,
                PlanSettings.convertToEntity(false));
            return RedirectToPage("./Details", new { id = result.PackagePlanId });
        }
        catch (Exception exception) when (
            exception is ArgumentException or InvalidOperationException or KeyNotFoundException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }
    }

    private async Task LoadDataAsync()
    {
        var orders = await _orderService.GetAll();
        AvailableOrders = orders
            .Where(order =>
                !order.PackagePlanId.HasValue &&
                order.Elements.Count > 0 &&
                order.Elements.All(element => !element.PalletId.HasValue))
            .ToList();
        SelectedOrders = AvailableOrders
            .Where(order => OrderIds.Contains(order.Id))
            .ToList();
        SettingsOptions = (await _settingsService.GetAll())
            .Where(settings => !settings.PackagePlanId.HasValue)
            .ToList();
        ActivePallets = await _palletService.GetActive();
    }

    private void SetDefaultSettings()
    {
        if (SettingsOptions.Count == 0)
        {
            PlanSettings = new SettingsViewModel
            {
                MaxLayers = 2,
                MaxSpaces = 5,
                MaxRotatableWeight = 100,
                MaxStackingHeight = 0,
                EndPlateAddition = 30,
                MaxElementStackingWeight = 40
            };
            return;
        }

        var defaults = SettingsOptions[0];
        PlanSettings = defaults.convertToViewModel(false);
    }

}
