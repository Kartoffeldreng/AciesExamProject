using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.SettingsPages;

public class DetailsModel : PageModel
{
    private readonly ISettingsService _context;
    public DetailsModel(ISettingsService context)
    {
        _context = context;
    }

    public SettingsViewModel Settings { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var settings = await _context.GetById(id);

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
