using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;
namespace AciesExamProject.Pages.ElementPages;

using AciesExamProject.Services.Interfaces;

public class IndexModel : PageModel {
    private readonly IElementService _context;

    public IndexModel(IElementService context) {
        _context = context;
    }

    public IList<ElementViewModel> Element { get; set; } = default!;

    public async Task OnGetAsync() {
        var elements = await _context.GetAll();

        Element = elements
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}