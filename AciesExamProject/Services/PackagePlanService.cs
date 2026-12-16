using AciesExamProject.Data;
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class PackagePlanService : IPackagePlanService {
    private readonly AppDbContext _context;
    private readonly IOrderService _orderService;
    private readonly IPalletService _palletService;
    private readonly IOptimizationAlgorithmService _optimizationAlgorithm;

    public PackagePlanService(
        AppDbContext context,
        IOrderService orderService,
        IPalletService palletService,
        IOptimizationAlgorithmService optimizationAlgorithm) {
        _context = context;
        _orderService = orderService;
        _palletService = palletService;
        _optimizationAlgorithm = optimizationAlgorithm;
    }
    
    
    public async Task<List<PackagePlan>> GetAllPlans() {
        return await _context.Set<PackagePlan>()
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedDate)
            .ThenByDescending(p => p.Id)
            .ToListAsync();
    }

    // Bruges til rediger / slet
    public async Task<PackagePlan?> GetPlanById(int planId) {
        return await _context.Set<PackagePlan>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == planId);
    }
    
    public async Task<PackingPlanResultDto> GenerateAndSavePlan(List<int> orderIds, Settings settings) {
        if (orderIds is null || orderIds.Count == 0) {
            throw new ArgumentException("Der skal være mindst en ordre.", nameof(orderIds));
        }

        ValidateSettings(settings);

        var orders = new List<Order>();
        foreach (var orderId in orderIds.Distinct()) {
            var order = await _orderService.GetById(orderId);
            if (order is null) {
                throw new KeyNotFoundException($"Ordren med Id {orderId} blev ikke fundet.");
            }

            if (order.PackagePlanId.HasValue || order.Elements.Any(element => element.PalletId.HasValue)) {
                throw new InvalidOperationException(
                    $"Ordren med Id {orderId} er allerede knyttet til en pakkeplan.");
            }
            
            orders.Add(order);
        }

        var activePallets = await _palletService.GetActive();

        await using var transaction = await _context.Database.BeginTransactionAsync();

        var plan = _optimizationAlgorithm.CalculatePackagePlan(orders, activePallets, settings);
        _context.Add(plan);
        await _context.SaveChangesAsync();

        foreach (var order in orders) {
            order.PackagePlanId = plan.Id;
        }

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return MapToResultDto(plan, orders.Select(o => o.Id).ToList());
    }

    private static void ValidateSettings(Settings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.MaxLayers <= 0 || settings.MaxSpaces <= 0)
        {
            throw new ArgumentException("Maks. lag og maks. pladser skal være større end 0.", nameof(settings));
        }

        if (settings.MaxRotatableWeight < 0 ||
            settings.MaxStackingHeight < 0 ||
            settings.EndPlateAddition < 0 ||
            settings.MaxElementStackingWeight < 0)
        {
            throw new ArgumentException("Vægtgrænser, stablehøjde og endestykkeplade må ikke være negative.", nameof(settings));
        }
    }
    
    // Bruges til at vise detaljer side
    public async Task<PackingPlanResultDto?> GetPlanResult(int planId) {
        var plan = await _context.Set<PackagePlan>()
            .AsNoTracking()
            .Include(p => p.Orders)
            .Include(p => p.Pallets)
            .ThenInclude(pal => pal.Elements)
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (plan is null) {
            return null;
        }

        var orderIds = plan.Orders
            .Select(o => o.Id)
            .Distinct()
            .OrderBy(id => id)
            .ToList();

        return MapToResultDto(plan, orderIds);
    }
    
    private static PackingPlanResultDto MapToResultDto(PackagePlan plan, IReadOnlyList<int> orderIds)
    {
        var palletDtos = plan.Pallets
            .OrderBy(p => p.Id)
            .Select(pallet =>
            {
                var placedElements = pallet.Elements
                    .OrderBy(e => e.SlotNumber)
                    .ThenBy(e => e.Id)
                    .Select(e => new PlacedElementDto(
                        ElementId: e.Id,
                        OrderId: e.OrderId,
                        Brand: e.Brand ?? string.Empty,
                        BatchNumber: e.BatchNumber,
                        SlotNo: e.SlotNumber,
                        Length: e.Length,
                        Width: e.Width,
                        Height: e.Height,
                        Weight: e.Weight,
                        IsRotated: false // Sæt til faktisk felt hvis I gemmer rotation på Element
                    ))
                    .ToList();

                var currentWeight = placedElements.Sum(e => e.Weight);
                var currentHeight = placedElements.Count > 0 ? placedElements.Max(e => e.Height) : 0.0;

                return new PalletResultDto(
                    PalletId: pallet.Id,
                    PalletType: pallet.Type ?? "Ukendt palle",
                    CurrentWeight: currentWeight,
                    MaxWeight: pallet.MaxWeight,
                    CurrentHeight: currentHeight,
                    MaxHeight: pallet.MaxHeight,
                    PlacedElements: placedElements
                );
            })
            .ToList();
        
        var totalCurrentWeight = palletDtos.Sum(p => p.CurrentWeight);
        var totalMaxWeight = palletDtos.Sum(p => p.MaxWeight);
        var totalUtilization = totalMaxWeight > 0
            ? Math.Round((totalCurrentWeight / totalMaxWeight) * 100, 1)
            : 0.0;

        return new PackingPlanResultDto(
            PackagePlanId: plan.Id,
            CreatedDate: plan.CreatedDate,
            Completed: plan.Completed,
            OrderIds: orderIds,
            Pallets: palletDtos,
            TotalUtilizationPercentage: totalUtilization,
            TotalPalletsUsed: palletDtos.Count
        );
    }

    public async Task<bool> UpdatePlan(PackagePlan plan) {
        ArgumentNullException.ThrowIfNull(plan);

        var existing = await _context.Set<PackagePlan>()
            .FirstOrDefaultAsync(p => p.Id == plan.Id);

        if (existing is null)
            return false;

        existing.CreatedDate = plan.CreatedDate;
        existing.Completed = plan.Completed;

        await _context.SaveChangesAsync();
        return true;
    }

    // Til toggle knap på oversigten
    public async Task<bool> SetCompleted(int planId, bool completed) {
        var existing = await _context.Set<PackagePlan>()
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (existing is null)
            return false;
        
        existing.Completed = completed;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePlan(int planId) {
        var existing = await _context.Set<PackagePlan>()
            .Include(p => p.Pallets)
            .ThenInclude(pal => pal.Elements)
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (existing is null)
            return false;

        foreach (var pallet in existing.Pallets)
        {
            foreach (var element in pallet.Elements)
            {
                element.PalletId = null;
                element.SlotNumber = null;
            }
        }
        

        var linkedOrders = await _context.Orders
            .Where(o => o.PackagePlanId == planId)
            .ToListAsync();

        foreach (var order in linkedOrders)
        {
            order.PackagePlanId = null;
        }

        if (existing.Pallets.Count > 0)
        {
            _context.RemoveRange(existing.Pallets);
        }

        _context.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
    
    
}