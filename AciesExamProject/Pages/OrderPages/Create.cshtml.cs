using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.OrderPages;

public class CreateModel : PageModel
{
    private readonly OrderService _context;

    public CreateModel(OrderService context)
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
        newOrder.UserId = "9ccaf725-a19d-40e5-acd7-fb7bf8fe779d";

        await _context.Create(newOrder);

        return RedirectToPage("./Index");
    }
}
