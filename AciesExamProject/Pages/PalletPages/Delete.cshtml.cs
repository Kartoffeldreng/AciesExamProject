using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PalletPages;

public class DeleteModel : PageModel
{
    private readonly PalletService _context;

    public DeleteModel(PalletService context)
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
        else
        {
            Pallet = pallet.convertToViewModel(true);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id) {

        if (_context.GetById == null)
            return NotFound();

        await _context.Delete(id);

        return RedirectToPage("./Index");
    }
}
