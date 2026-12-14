using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.ElementPages;

public class EditModel : PageModel
{
    private readonly IElementService _context;

    public EditModel(IElementService context)
    {
        _context = context;
    }

    [BindProperty]
    public ElementViewModel Element { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var element = await _context.GetById(id);

        if (element is null)
        {
            return NotFound();
        }
        Element = element.convertToViewModel(true);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if(!ModelState.IsValid) {
            return Page();
        }

        Element element = Element.convertToEntity(true);

        bool success = await _context.Update(element);

        if (!success) {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
