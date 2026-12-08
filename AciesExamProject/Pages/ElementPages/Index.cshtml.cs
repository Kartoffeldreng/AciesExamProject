using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AciesExamProject.Models;
using AciesExamProject.Data;

namespace AciesExamProject.Pages.ElementPages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<ElementViewModel> Element { get; set; } = default!;

    public async Task OnGetAsync() {
        Element = await _context.Elements
            .Select(e => new ElementViewModel {
                Id = e.Id,
                Height = e.Height,
                Width = e.Width,
                Length = e.Length,
                Weight = e.Weight,
                Rotatable = e.Rotatable,
                SpecialElement = e.SpecialElement,
                PalletType = e.PalletType,
                BatchNumber = e.BatchNumber,
                IsGeometry = e.IsGeometry,
                Brand = e.Brand,
                SlotNumber = e.SlotNumber,
                PalletId = e.PalletId,
                OrderId = e.OrderId
            })
            .ToListAsync();
    }
}
