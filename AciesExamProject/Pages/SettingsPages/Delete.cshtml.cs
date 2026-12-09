using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.SettingsPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var settings = await _context.Settings.FindAsync(id);
        if (settings != null)
        {
            _context.Settings.Remove(settings);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
