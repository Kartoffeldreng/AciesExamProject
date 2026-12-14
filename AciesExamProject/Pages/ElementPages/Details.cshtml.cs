using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.ElementPages;

public class DetailsModel : PageModel
{
    private readonly IElementService _context;
    public DetailsModel(IElementService context)
    {
        _context = context;
    }

    public ElementViewModel Element { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id){

        var element = await _context.GetById(id);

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
