using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.PalletPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<PalletViewModel> Pallet { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Pallet = await _context.Pallets
            .Select(p => p.convertToViewModel(true))
            .ToListAsync();
    }
}
