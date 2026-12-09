using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.PackagePlanPages;

public class IndexModel : PageModel {
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context) {
        _context = context;
    }

    public IList<PackagePlanViewModel> PackagePlan { get; set; } = default!;

    public async Task OnGetAsync() {
        PackagePlan = await _context.PackagePlans
            .Select(p => p.convertToViewModel(true))
            .ToListAsync();
    }
}
