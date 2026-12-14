using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class EditModel : PageModel
{
    private readonly PackagePlanService _context;

    public EditModel(PackagePlanService context)
    {
        _context = context;
    }

    [BindProperty]
    public PackagePlanViewModel PackagePlan { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var packageplan = await _context.GetPlanById(id);
        if (packageplan is null)
        {
            return NotFound();
        }
        PackagePlan = packageplan.convertToViewModel(true);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        PackagePlan packagePlan = PackagePlan.convertToEntity(true);

        bool success = await _context.UpdatePlan(packagePlan);

        if (!success) {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
