using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.PalletPages;

public class EditModel : PageModel
{
    private readonly IPalletService _context;

    public EditModel(IPalletService context)
    {
        _context = context;
    }

    [BindProperty]
    public PalletViewModel Pallet { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {

        var pallet = await _context.GetById(id);
        if (pallet is null)
        {
            return NotFound();
        }
        Pallet = pallet.convertToViewModel(true);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync() {
        if (!ModelState.IsValid) {
            return Page();
        }

        Pallet pallet = Pallet.convertToEntity(true);

        bool success = await _context.Update(pallet);

        if (!success) {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
