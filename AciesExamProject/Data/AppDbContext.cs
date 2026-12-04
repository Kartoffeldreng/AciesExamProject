using AciesExamProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Element> Elements => Set<Element>();
    public DbSet<Pallet> Pallets => Set<Pallet>();
    public DbSet<Settings> Settings => Set<Settings>();
    public DbSet<PackagePlan> PackagePlans => Set<PackagePlan>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Users 1..* Order
        builder.Entity<Order>()
            .HasOne<IdentityUser>()
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        // PackagePlan 1..* Order
        builder.Entity<Order>()
            .HasOne(o => o.PackagePlan)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
        
        // PackagePlan 1:1 Settings
        builder.Entity<PackagePlan>()
            .HasOne(p => p.Settings)
            .WithOne()
            .HasForeignKey<Settings>(s => s.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        // PackagePlan 1..* Pallet
        builder.Entity<Pallet>()
            .HasOne<PackagePlan>()
            .WithMany(p => p.Pallets)
            .HasForeignKey(p => p.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Order 1..* Element
        builder.Entity<Element>()
            .HasOne<Order>()
            .WithMany(o => o.Elements)
            .HasForeignKey(e => e.OrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        // Pallet 1..* Element
        builder.Entity<Element>()
            .HasOne<Pallet>()
            .WithMany(p => p.Elements)
            .HasForeignKey(e => e.PalletId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}