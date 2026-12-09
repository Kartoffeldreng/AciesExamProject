using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.OrderPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context){
        _context = context;
    }

    [BindProperty]
    public OrderViewModel Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id){
        if (id is null){
            return NotFound();
        }

        var order = await _context.Orders
            .FirstOrDefaultAsync(m => m.Id == id);

        if (order is null){
            return NotFound();
        }

        Order = order.convertToViewModel(true);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id){
        if (id is null){
            return NotFound();
        }

        var order = await _context.Orders.FindAsync(id);

        if (order != null){
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
