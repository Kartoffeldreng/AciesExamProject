using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DeleteModel : PageModel
{
    private readonly IPackagePlanService _packagePlanService;

    public DeleteModel(IPackagePlanService packagePlanService)
    {
        _packagePlanService = packagePlanService;
    }

    [BindProperty]
    public PackagePlanViewModel PackagePlan { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var packageplan = await _packagePlanService.GetPlanById(id);
        if (packageplan is null)
        {
            return NotFound();
        }
        else
        {
            PackagePlan = packageplan.ConvertToViewModel(true);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id) {

        var packagePlan = await _packagePlanService.GetPlanById(id);
        
        if (packagePlan != null)
        {
            await _packagePlanService.DeletePlan(id);
        }

        return RedirectToPage("./Index");
    }
}
