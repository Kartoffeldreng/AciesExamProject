using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.SettingsPages;

public class EditModel : PageModel
{
    private readonly ISettingsService _context;

    public EditModel(ISettingsService context)
    {
        _context = context;
    }

    [BindProperty]
    public SettingsViewModel Settings { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var settings = await _context.GetById(id);

        if (settings is null)
        {
            return NotFound();
        }
        Settings = settings.convertToViewModel(true);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Settings settings = Settings.convertToEntity(true);

        bool success = await _context.Update(settings);

        if (!success) {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
