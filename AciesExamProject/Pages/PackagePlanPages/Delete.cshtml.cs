using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.PackagePlanPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PackagePlanViewModel PackagePlan { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var packageplan = await _context.PackagePlans.FirstOrDefaultAsync(m => m.Id == id);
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var packagePlan = await _context.PackagePlans.FindAsync(id);

        if (packagePlan != null){
            _context.PackagePlans.Remove(packagePlan);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
