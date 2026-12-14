using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;

namespace AciesExamProject.Pages.PalletPages;

public class IndexModel : PageModel
{
    private readonly IPalletService _context;

    public IndexModel(IPalletService context)
    {
        _context = context;
    }

    public IList<PalletViewModel> Pallet { get; set; } = default!;

    public async Task OnGetAsync() {
        var pallets = await _context.GetAll();

        Pallet = pallets
            .Select(e => e.convertToViewModel(true))
            .ToList();
    }
}
