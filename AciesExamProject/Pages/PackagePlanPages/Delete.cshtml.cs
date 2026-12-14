using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DeleteModel : PageModel
{
    private readonly PackagePlanService _packagePlanService;

    public DeleteModel(PackagePlanService packagePlanService)
    {
        _packagePlanService = packagePlanService;
    }

    [BindProperty]
    public PackagePlanViewModel PackagePlan { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var packageplan = await _packagePlanService.GetPlanById(id.Value);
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var packagePlan = await _packagePlanService.GetPlanById(id.Value);
        
        if (packagePlan != null)
        {
            await _packagePlanService.DeletePlan(id.Value);
        }

        return RedirectToPage("./Index");
    }
}
