using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.ElementPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Element Element { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var element = await _context.Elements.FirstOrDefaultAsync(m => m.Id == id);
        if (element is null)
        {
            return NotFound();
        }
        else
        {
            Element = element;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var element = await _context.Elements.FindAsync(id);
        if (element != null)
        {
            Element = element;
            _context.Elements.Remove(Element);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
