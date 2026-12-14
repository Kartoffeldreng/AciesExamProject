using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class CreateModel : PageModel
{
    private readonly IOrderService _context;

    public CreateModel(IOrderService context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public OrderViewModel Order { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Order newOrder = Order.convertToEntity(false);

        // Midlertidig bruger til test
        newOrder.UserId = "3334a143-0f85-4d20-9b1a-61386469e170";

        await _context.Create(newOrder);

        return RedirectToPage("./Index");
    }
}
