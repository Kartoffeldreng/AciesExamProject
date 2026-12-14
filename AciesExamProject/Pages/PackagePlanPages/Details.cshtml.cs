using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DetailsModel : PageModel
{
    private readonly PackagePlanService _context;
    public DetailsModel(PackagePlanService context)
    {
        _context = context;
    }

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
}
