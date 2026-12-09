
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.ElementPages;

public class CreateModel : PageModel {
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context) {
        _context = context;
    }

    [BindProperty]
    public ElementViewModel Element { get; set; } = new();

    public IActionResult OnGet() {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Element newElement = Element.convertToEntity(false);

        _context.Elements.Add(newElement);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
