using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;
using System.Security.Claims;

namespace AciesExamProject.Pages.OrderPages;

public class IndexModel : PageModel
{
    private readonly IOrderService _context;
    private readonly IImportService _importService;

    public IndexModel(IOrderService context, IImportService importService)
    {
        _context = context;
        _importService = importService;
    }

    public IList<OrderViewModel> Order { get; set; } = default!;

    [BindProperty]
    public IFormFile? CsvFile { get; set; }

    public async Task OnGetAsync() {
        var orders = await _context.GetAll();

        Order = orders
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }

    public async Task<IActionResult> OnPostImportAsync()
    {
        if (CsvFile is null || CsvFile.Length == 0)
        {
            ModelState.AddModelError(nameof(CsvFile), "Vælg en CSV-fil, der ikke er tom.");
            await OnGetAsync();
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        try
        {
            await using var stream = CsvFile.OpenReadStream();
            var importedOrder = await _importService.ImportFromCsv(stream, userId);
            return RedirectToPage("/PackagePlanPages/Wizard", new { orderId = importedOrder.Id });
        }
        catch (Exception exception) when (
            exception is ArgumentException or FormatException or InvalidDataException)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await OnGetAsync();
            return Page();
        }
    }
}