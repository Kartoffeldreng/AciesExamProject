using AciesExamProject.Data;
using AciesExamProject.Models;
using AciesExamProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Services;

public class ElementService : IElementService {
    private readonly AppDbContext _context;

    public ElementService(AppDbContext context) {
        _context = context;
    }

    public async Task<List<Element>> GetAll() {
        return await _context.Elements
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<List<Element>> GetByOrderId(int orderId) {
        return await _context.Elements
            .AsNoTracking()
            .Where(e => e.OrderId == orderId)
            .OrderBy(e => e.Id)
            .ToListAsync();
    }

    public async Task<Element?> GetById(int? id) {
        if (id == null) {
            return null;
        }

        return await _context.Elements
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<Element> Create(Element element) {
        ValidateElement(element);

        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == element.OrderId);
        if (order is null)
        {
            throw new ArgumentException($"Ordren med Id {element.OrderId} findes ikke", nameof(element));
        }

        if (order.Completed || order.PackagePlanId.HasValue)
        {
            throw new InvalidOperationException("Der kan ikke tilføjes elementer til en afsluttet ordre eller en ordre med pakkeplan.");
        }

        element.PalletId = null;
        element.SlotNumber = null;
        _context.Elements.Add(element);
        await _context.SaveChangesAsync();
        return element;
    }

    public async Task<bool> Update(Element element) {
        ValidateElement(element);

        var existing = await _context.Elements
            .Include(e => e.Order)
            .FirstOrDefaultAsync(e => e.Id == element.Id);

        if (existing is null)
        {
            return false;
        }

        if (existing.Order is not null && existing.Order.Completed) {
            return false;
        }
        
        existing.Length = element.Length;
        existing.Width = element.Width;
        existing.Height = element.Height;
        existing.Weight = element.Weight;
        existing.BatchNumber = element.BatchNumber;
        existing.OrderId = element.OrderId;
        existing.PalletId = element.PalletId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> Delete(int id) {
        var existing = await _context.Elements
            .Include(e => e.Order)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (existing is null) {
            return false;
        }

        if (existing.PalletId.HasValue) {
            return false;
        }

        if (existing.Order is not null && existing.Order.Completed) {
            return false;
        }

        _context.Elements.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    private static void ValidateElement(Element element) {
        ArgumentNullException.ThrowIfNull(element);

        if (element.OrderId <= 0) {
            throw new ArgumentException("OrderId skal være større end 0.", nameof(element));
        }
        
        if (element.Length < 0 || element.Width < 0 || element.Height < 0 ||
            element.Weight < 0 || element.BatchNumber < 0) {
            throw new ArgumentException("Mål, vægt og batchnumber må ikke være negative.", nameof(element));
        }
    }
    
}