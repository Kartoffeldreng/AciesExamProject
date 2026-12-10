using AciesExamProject.Data;
using AciesExamProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class SettingsService
{
    private readonly AppDbContext _context;

    public SettingsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Settings>> GetAll()
    {
        return await _context.Settings
            .AsNoTracking()
            .OrderByDescending(s => s.Id)
            .ToListAsync();
    }

    public async Task<Settings?> GetById(int id)
    {
        return await _context.Settings
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Settings> Create(Settings settings)
    {
        ValidateSettings(settings);

        _context.Settings.Add(settings);
        await _context.SaveChangesAsync();
        return settings;
    }

    public async Task<bool> Update(Settings settings)
    {
        ValidateSettings(settings);
        
        var existing = await _context.Settings
            .FirstOrDefaultAsync(s => s.Id == settings.Id);

        if (existing is null)
        {
            return false;
        }

        existing.AllowRotateGeometryOverMaxHeight = settings.AllowRotateGeometryOverMaxHeight;
        existing.EndPlateAddition = settings.EndPlateAddition;
        existing.HeightWidthFactor = settings.HeightWidthFactor;
        existing.HeightWidthFactorSingleElement = settings.HeightWidthFactorSingleElement;
        existing.MaxElementStackingWeight = settings.MaxElementStackingWeight;
        existing.MaxLayers = settings.MaxLayers;
        existing.MaxRotatableWeight = settings.MaxRotatableWeight;
        existing.MaxSpaces = settings.MaxSpaces;
        existing.MaxStackingHeight = settings.MaxStackingHeight;
        existing.PackagePlanId = settings.PackagePlanId;
        
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id)
    {
        var existing = await _context.Settings
            .FirstOrDefaultAsync(s => s.Id == id);

        if (existing is null)
        {
            return false;
        }

        if (existing.PackagePlanId.HasValue)
        {
            return false;
        }
        
        _context.Settings.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
    

    private static void ValidateSettings(Settings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.MaxLayers <= 0)
            throw new ArgumentException("MaxLayers skal være større end 0.", nameof(settings));

        if (settings.MaxSpaces <= 0)
            throw new ArgumentException("MaxSpaces skal være større end 0.", nameof(settings));

        if (settings.MaxRotatableWeight < 0 ||
            settings.HeightWidthFactor < 0 ||
            settings.HeightWidthFactorSingleElement < 0 ||
            settings.MaxStackingHeight < 0 ||
            settings.EndPlateAddition < 0 ||
            settings.MaxElementStackingWeight < 0)
        {
            throw new ArgumentException(
                "Vægtgrænser, faktorer, højde og endestykkeplade må ikke være negative.",
                nameof(settings));
        }

        if (settings.PackagePlanId.HasValue && settings.PackagePlanId.Value <= 0)
            throw new ArgumentException("PackagePlanId skal være større end 0.", nameof(settings));
    }
}