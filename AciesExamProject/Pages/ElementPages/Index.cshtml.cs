using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.ElementPages;

public class IndexModel : PageModel{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) {
        _context = context;
    }

    public IList<ElementViewModel> Element { get; set; } = default!;

    public async Task OnGetAsync() {
        Element = await _context.Elements
            .Select(e => e.convertToViewModel(true))
            .ToListAsync();
    }
}