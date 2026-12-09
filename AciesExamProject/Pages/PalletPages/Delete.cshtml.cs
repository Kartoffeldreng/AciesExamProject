using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.PalletPages;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PalletViewModel Pallet { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pallet = await _context.Pallets.FirstOrDefaultAsync(m => m.Id == id);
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pallet = await _context.Pallets.FindAsync(id);
        if (pallet != null)
        {
            _context.Pallets.Remove(pallet);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
