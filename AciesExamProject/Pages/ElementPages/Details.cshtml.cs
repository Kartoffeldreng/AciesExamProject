using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.ElementPages;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public ElementViewModel Element { get; set; } = default!;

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
            Element = element.convertToViewModel(true);
        }

        return Page();
    }
}
