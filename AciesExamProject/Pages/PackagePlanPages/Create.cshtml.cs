using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.PackagePlanPages;

public class CreateModel : PageModel{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context){
        _context = context;
    }

    public IActionResult OnGet(){
        return Page();
    }

    [BindProperty]
    public PackagePlanViewModel PackagePlan { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) {
            return Page();
        }

        PackagePlan newPackagePlan = PackagePlan.convertToEntity(false);

        _context.PackagePlans.Add(newPackagePlan);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
