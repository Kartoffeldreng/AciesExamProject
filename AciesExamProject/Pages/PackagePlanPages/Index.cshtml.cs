using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.PackagePlanPages;

public class IndexModel : PageModel {
    private readonly IPackagePlanService _packagePlanService;

    public IndexModel(IPackagePlanService packagePlanService) {
        _packagePlanService = packagePlanService;
    }

    public IList<PackagePlanViewModel> PackagePlan { get; set; } = default!;

    public async Task OnGetAsync() {
        
      var packagePlans = await _packagePlanService.GetAllPlans();

        PackagePlan = packagePlans
            .Select(e => e.ConvertToViewModel(true))
            .ToList();
    }
}
