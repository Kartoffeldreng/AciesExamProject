
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.ElementPages;

public class CreateModel : PageModel {
    private readonly IElementService _context;

    public CreateModel(IElementService context) {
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

        await _context.Create(newElement);

        return RedirectToPage("./Index");
    }
}
