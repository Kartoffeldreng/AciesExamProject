using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;
using System.Security.Claims;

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
    public OrderViewModel Order { get; set; } = new();

    public async Task<IActionResult> OnPostAsync() {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return Challenge();
        }

        Order.UserId = userId;
        Order.CreatedDate = DateTime.Now;
        Order.Completed = false;
        Order.PackagePlanId = null;
        ModelState.Remove("Order.UserId");

        if (!ModelState.IsValid) {
            return Page();
        }

        Order newOrder = Order.convertToEntity(false);
        var createdOrder = await _context.Create(newOrder);
        return RedirectToPage("./Details", new { id = createdOrder.Id });
    }
}
