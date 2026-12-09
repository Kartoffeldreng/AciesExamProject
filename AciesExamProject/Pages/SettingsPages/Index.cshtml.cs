using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.SettingsPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<SettingsViewModel> Settings { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Settings = await _context.Settings
            .Select(s => s.convertToViewModel(true))
            .ToListAsync();
    }
}
