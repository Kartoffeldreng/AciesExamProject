using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.SettingsPages;

public class IndexModel : PageModel
{
    private readonly SettingsService _context;

    public IndexModel(SettingsService context)
    {
        _context = context;
    }

    public IList<SettingsViewModel> Settings { get; set; } = default!;

    public async Task OnGetAsync() {
        var settings = await _context.GetAll();

        Settings = settings
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}
