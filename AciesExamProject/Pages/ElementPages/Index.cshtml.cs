using Microsoft.AspNetCore.Mvc.RazorPages;
using AciesExamProject.Models;
using AciesExamProject.Services;
namespace AciesExamProject.Pages.ElementPages;

public class IndexModel : PageModel {
    private readonly ElementService _context;

    public IndexModel(ElementService context) {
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