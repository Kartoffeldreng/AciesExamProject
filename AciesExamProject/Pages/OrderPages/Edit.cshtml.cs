using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class EditModel : PageModel
{
    private readonly IOrderService _context;

    public EditModel(IOrderService context)
    {
        _context = context;
    }

    [BindProperty]
    public OrderViewModel Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var order = await _context.GetById(id);

        if (order is null)
        {
            return NotFound();
        }

        Order = order.convertToViewModel(true);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        var existingOrder = await _context.GetById(Order.Id);
        if (existingOrder is null)
        {
            return NotFound();
        }

        Order order = Order.convertToEntity(true);
        order.Elements = existingOrder.Elements;

        bool success = await _context.Update(order);

        if (!success) {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
