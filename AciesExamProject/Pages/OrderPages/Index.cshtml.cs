using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.OrderPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<OrderViewModel> Order { get; set; } = default!;

    public async Task OnGetAsync() {
        Order = await _context.Orders
            .Select(o => o.convertToViewModel(true))
            .ToListAsync();
    }
}
