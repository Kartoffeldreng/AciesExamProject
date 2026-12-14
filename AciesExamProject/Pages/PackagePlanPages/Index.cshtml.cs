using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class IndexModel : PageModel {
    private readonly PackagePlanService _context;

    public IndexModel(PackagePlanService context) {
        _context = context;
    }

    public IList<PackagePlanViewModel> PackagePlan { get; set; } = default!;

    public async Task OnGetAsync() {
        var packagePlans = await _context.GetAllPlans();

        PackagePlan = packagePlans
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}
