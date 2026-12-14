using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services.Interfaces;
using AciesExamProject.Services;

namespace AciesExamProject.Pages.PalletPages;

public class DetailsModel : PageModel
{
    private readonly IPalletService _context;
    public DetailsModel(IPalletService context)
    {
        _context = context;
    }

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
}
