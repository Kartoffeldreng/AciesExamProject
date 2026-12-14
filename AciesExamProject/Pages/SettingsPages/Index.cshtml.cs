using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.SettingsPages;

public class IndexModel : PageModel
{
    private readonly ISettingsService _context;

    public IndexModel(ISettingsService context)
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
