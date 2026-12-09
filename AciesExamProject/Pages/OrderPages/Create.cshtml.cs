using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.OrderPages;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public OrderViewModel Order { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Order newOrder = Order.convertToEntity(false);

        // Midlertidig bruger til test
        newOrder.UserId = "9ccaf725-a19d-40e5-acd7-fb7bf8fe779d";

        _context.Orders.Add(newOrder);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
