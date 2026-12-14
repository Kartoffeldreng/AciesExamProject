using AciesExamProject.Data;
using AciesExamProject.DTOs;
using AciesExamProject.Models;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class PackagePlanService
{
    private readonly AppDbContext _context;
    private readonly OrderService _orderService;
    private readonly PalletService _palletService;
    private readonly SettingsService _settingsService;
    private readonly IOptimizationAlgorithmService _optimizationAlgorithm;

    public PackagePlanService(
        AppDbContext context,
        OrderService orderService,
        PalletService palletService,
        SettingsService settingsService,
        IOptimizationAlgorithmService optimizationAlgorithm)
    {
        _context = context;
        _orderService = orderService;
        _palletService = palletService;
        _settingsService = settingsService;
        _optimizationAlgorithm = optimizationAlgorithm;
    }
    
    
    public async Task<List<PackagePlan>> GetAllPlans()
    {
        return await _context.Set<PackagePlan>()
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedDate)
            .ThenByDescending(p => p.Id)
            .ToListAsync();
    }

    // Bruges til rediger / slet
    public async Task<PackagePlan?> GetPlanById(int planId)
    {
        return await _context.Set<PackagePlan>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == planId);
    }
    
    public async Task<PackingPlanResultDto> GenerateAndSavePlan(List<int> orderIds, int? settingsId = null)
    {
        if (orderIds is null || orderIds.Count == 0)
        {
            throw new ArgumentException("Der skal være mindst en ordre.", nameof(orderIds));
        }

        var orders = new List<Order>();
        foreach (var orderId in orderIds.Distinct())
        {
            var order = await _orderService.GetById(orderId);
            if (order is null)
            {
                throw new KeyNotFoundException($"Ordren med Id {orderId} blev ikke fundet.");
            }
            
            orders.Add(order);
        }

        var activePallets = await _palletService.GetActive();

        Settings? settings = settingsId.HasValue
            ? await _settingsService.GetById(settingsId.Value)
            : (await _settingsService.GetAll()).FirstOrDefault();

        if (settings is null)
        {
            throw new InvalidOperationException("Der blev ikke fundet nogen indstillinger.");
        }

        var plan = _optimizationAlgorithm.CalculatePackagePlan(orders, activePallets, settings);

        _context.Add(plan);
        await _context.SaveChangesAsync();

        foreach (var order in orders)
        {
            order.PackagePlanId = plan.Id;
        }

        await _context.SaveChangesAsync();

        return MapToResultDto(plan, orders.Select(o => o.Id).ToList());
    }
    
    // Bruges til at vise detaljer side
    public async Task<PackingPlanResultDto?> GetPlanResult(int planId)
    {
        var plan = await _context.Set<PackagePlan>()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (plan is null)
        {
            return null;
        }

        var orderIds = await _context.Orders
            .AsNoTracking()
            .Where(o => o.PackagePlanId == planId)
            .Select(o => o.Id)
            .ToListAsync();

        return MapToResultDto(plan, orderIds);
    }
    
    private static PackingPlanResultDto MapToResultDto(PackagePlan plan, IReadOnlyList<int> orderIds)
    {
        var pallets = Array.Empty<PalletResultDto>();

        return new PackingPlanResultDto(
            PackagePlanId: plan.Id,
            CreatedDate: plan.CreatedDate,
            Completed: plan.Completed,
            OrderIds: orderIds,
            Pallets: pallets,
            TotalUtilizationPercentage: 0.0,
            TotalPalletsUsed: pallets.Length
        );
    }

    public async Task<bool> UpdatePlan(PackagePlan plan)
    {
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
    public async Task<bool> SetCompleted(int planId, bool completed)
    {
        var existing = await _context.Set<PackagePlan>()
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (existing is null)
            return false;
        
        existing.Completed = completed;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePlan(int planId)
    {
        var existing = await _context.Set<PackagePlan>()
            .FirstOrDefaultAsync(p => p.Id == planId);

        if (existing is null)
            return false;

        var linkedOrders = await _context.Orders
            .Where(o => o.PackagePlanId == planId)
            .ToListAsync();

        foreach (var order in _context.Orders)
        {
            order.PackagePlanId = null;
        }

        _context.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
    
    
}