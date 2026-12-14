using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PalletPages;

public class CreateModel : PageModel
{
    private readonly PalletService _context;

    public CreateModel(PalletService context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public PalletViewModel Pallet { get; set; } = default!;

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Pallet newPallet = Pallet.convertToEntity(false);

        await _context.Create(newPallet);

        return RedirectToPage("./Index");
    }
}