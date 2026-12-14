using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class DeleteModel : PageModel
{
    private readonly IOrderService _context;

    public DeleteModel(IOrderService context){
        _context = context;
    }

    [BindProperty]
    public OrderViewModel Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id){

        var order = await _context.GetById(id);

        if (order is null){
            return NotFound();
        }

        Order = order.convertToViewModel(true);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id){

        if (_context.GetById == null)
            return NotFound();

        await _context.Delete(id);

        return RedirectToPage("./Index");
    }
}
