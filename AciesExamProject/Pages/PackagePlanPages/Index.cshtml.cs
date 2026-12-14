using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class IndexModel : PageModel {
    private readonly PackagePlanService _packagePlanService;

    public IndexModel(PackagePlanService packagePlanService) {
        _packagePlanService = packagePlanService;
    }

    public IList<PackagePlanViewModel> PackagePlan { get; set; } = default!;

    public async Task OnGetAsync() {
        PackagePlan = await _packagePlanService.PackagePlans
            .Select(p => p.ConvertToViewModel(true))
            .ToListAsync();
        
      var packagePlans = await _packagePlanService.GetAllPlans();

        PackagePlan = packagePlans
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}
