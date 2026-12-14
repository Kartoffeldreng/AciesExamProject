using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services.Interfaces;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.SettingsPages;

public class CreateModel : PageModel
{
    private readonly ISettingsService _context;

    public CreateModel(ISettingsService context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public SettingsViewModel Settings { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Settings newSettings = Settings.convertToEntity(false);

        await _context.Create(newSettings);

        return RedirectToPage("./Index");
    }
}
