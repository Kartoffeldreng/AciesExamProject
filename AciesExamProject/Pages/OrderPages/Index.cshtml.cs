using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.OrderPages;

public class IndexModel : PageModel
{
    private readonly IOrderService _context;

    public IndexModel(IOrderService context)
    {
        _context = context;
    }

    public IList<OrderViewModel> Order { get; set; } = default!;

    public async Task OnGetAsync() {
        var orders = await _context.GetAll();

        Order = orders
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}