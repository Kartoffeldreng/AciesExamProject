using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class DetailsModel : PageModel
{
    private readonly IOrderService _context;
    public DetailsModel(IOrderService context)
    {
        _context = context;
    }

    public OrderViewModel Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id){

        var order = await _context.GetById(id);

        if (order is null)
        {
            return NotFound();
        }
        else
        {
            Order = order.convertToViewModel(true);
        }

        return Page();
    }
}
