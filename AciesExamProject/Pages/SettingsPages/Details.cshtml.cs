using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.SettingsPages;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;
    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public SettingsViewModel Settings { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var settings = await _context.Settings.FirstOrDefaultAsync(m => m.Id == id);
        if (settings is null)
        {
            return NotFound();
        }
        else
        {
            Settings = settings.convertToViewModel(true);
        }

        return Page();
    }
}
