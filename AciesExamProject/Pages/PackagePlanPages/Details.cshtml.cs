using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.DTOs;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DetailsModel : PageModel
{   
    private readonly PackagePlanService _packagePlanService;
    
    public DetailsModel(PackagePlanService packagePlanService)
    {
        _packagePlanService = packagePlanService;
    }

    public PackingPlanResultDto PlanResult { get; set; } = default!;
    
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var result = await _packagePlanService.GetPlanResult(id.Value);
        if (result is null)
        {
            return NotFound();
        }

        PlanResult = result;
        return Page();
    }
}
