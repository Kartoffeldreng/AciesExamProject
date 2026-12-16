using AciesExamProject.Data;
using AciesExamProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class PalletService : IPalletService {
    private readonly AppDbContext _context;

    public PalletService(AppDbContext context) {
        _context = context;
    }

    public async Task<List<Pallet>> GetAll() {
        return await _context.Pallets
            .AsNoTracking()
            .Where(p => !p.PackagePlanId.HasValue)
            .OrderBy(p => p.Type)
            .ThenBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<List<Pallet>> GetActive() {
        return await _context.Pallets
            .AsNoTracking()
            .Where(p => p.Active && !p.PackagePlanId.HasValue)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Pallet?> GetById(int id) {
        return await _context.Pallets
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Pallet> Create(Pallet pallet) {
        ValidatePallet(pallet);

        _context.Add(pallet);
        await _context.SaveChangesAsync();
        return pallet;
    }

    public async Task<bool> Update(Pallet pallet) {
        ValidatePallet(pallet);

        var existing = await _context.Pallets.FirstOrDefaultAsync(p => p.Id == pallet.Id);
        if (existing is null) return false;
        if (existing.PackagePlanId.HasValue) return false;
        
        existing.Type = pallet.Type;
        existing.Length = pallet.Length;
        existing.Width = pallet.Width;
        existing.Height = pallet.Height;
        existing.Weight = pallet.Weight;
        existing.MaxHeight = pallet.MaxHeight;
        existing.MaxWeight = pallet.MaxWeight;
        existing.ExcessLength = pallet.ExcessLength;
        existing.SpecialPallet = pallet.SpecialPallet;
        existing.SpaceBuffer = pallet.SpaceBuffer;
        existing.Active = pallet.Active;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id) {
        var existingPallet = await _context.Pallets
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (existingPallet is null) {
            return false;
        }

        var isAssignedToPallet = existingPallet.PackagePlanId.HasValue;
        var hasElements = await _context.Elements
            .AnyAsync(e => e.PalletId == id);

        if (isAssignedToPallet || hasElements) {
            return false;
        }

        _context.Pallets.Remove(existingPallet);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void ValidatePallet(Pallet pallet) {
        // Håndterer om en pallet eksisterer
        ArgumentNullException.ThrowIfNull(pallet); 

        // Sikrer at typen på pallen skal udfyldes
        if (string.IsNullOrWhiteSpace(pallet.Type)) {
            throw new ArgumentException("Type skal udfyldes.", nameof(pallet));
        }

        // Tjekker grænseværdier
        if (pallet.Length < 0 || pallet.Width < 0 || pallet.Height < 0 || pallet.Weight < 0 || pallet.MaxWeight < 0 || pallet.MaxHeight < 0 || pallet.ExcessLength < 0 || pallet.SpaceBuffer < 0) {
            throw new ArgumentException("Mål og maksimal belastning må ikke være negative", nameof(pallet));
        }
    }
}