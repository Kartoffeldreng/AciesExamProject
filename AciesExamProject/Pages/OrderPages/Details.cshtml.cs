using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class DetailsModel : PageModel
{
    private readonly IOrderService _context;
    private readonly IElementService _elementService;
    private readonly IPalletService _palletService;

    public DetailsModel(
        IOrderService context,
        IElementService elementService,
        IPalletService palletService)
    {
        _context = context;
        _elementService = elementService;
        _palletService = palletService;
    }

    public OrderViewModel Order { get; set; } = default!;
    public IList<ElementViewModel> Elements { get; set; } = [];

    [BindProperty]
    public ElementViewModel Element { get; set; } = new();

    public IList<string> ActivePalletTypes { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(int id)
    {
        return await LoadOrderAsync(id);
    }

    public async Task<IActionResult> OnPostAddElementAsync(int id)
    {
        var order = await _context.GetById(id);
        if (order is null)
        {
            return NotFound();
        }

        await PopulatePageAsync(order);
        Element.OrderId = id;
        Element.PalletId = null;
        Element.SlotNumber = null;
        ModelState.Remove("Element.OrderId");
        ModelState.Remove("Element.PalletId");
        ModelState.Remove("Element.SlotNumber");

        if (order.Completed || order.PackagePlanId.HasValue)
        {
            ModelState.AddModelError(string.Empty, "Der kan ikke tilføjes elementer til en afsluttet ordre eller en ordre med pakkeplan.");
            return Page();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var palletType = ActivePalletTypes.FirstOrDefault(type =>
            string.Equals(type, Element.PalletType, StringComparison.OrdinalIgnoreCase));
        if (palletType is null)
        {
            ModelState.AddModelError("Element.PalletType", "Vælg en aktiv palletype.");
            return Page();
        }

        Element.PalletType = palletType;

        try
        {
            await _elementService.Create(Element.convertToEntity(false));
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return Page();
        }

        return RedirectToPage("./Details", new { id });
    }

    private async Task<IActionResult> LoadOrderAsync(int id)
    {
        var order = await _context.GetById(id);
        if (order is null)
        {
            return NotFound();
        }

        await PopulatePageAsync(order);
        return Page();
    }

    private async Task PopulatePageAsync(Order order)
    {
        Order = order.convertToViewModel(true);
        Elements = order.Elements
            .OrderBy(element => element.Id)
            .Select(element => element.convertToViewModel(true))
            .ToList();
        ActivePalletTypes = (await _palletService.GetActive())
            .Select(pallet => pallet.Type)
            .Where(type => !string.IsNullOrWhiteSpace(type))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
