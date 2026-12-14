using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DeleteModel : PageModel
{
    private readonly PackagePlanService _context;

    public DeleteModel(PackagePlanService context)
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
        else
        {
            PackagePlan = packageplan.convertToViewModel(true);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id) {

        if (_context.GetPlanById == null)
            return NotFound();

        await _context.DeletePlan(id);

        return RedirectToPage("./Index");
    }
}
