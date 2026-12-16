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
    public DbSet<PostalCode> PostalCodes => Set<PostalCode>();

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

        // PackagePlan 0..1 -> 1..* Order
        builder.Entity<Order>()
            .HasOne(o => o.PackagePlan)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<PostalCode>()
            .Property(p => p.ZipCode)
            .HasMaxLength(20)
            .IsRequired();

        builder.Entity<PostalCode>()
            .Property(p => p.CityName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Entity<PostalCode>()
            .HasIndex(p => p.ZipCode)
            .IsUnique();

        builder.Entity<Order>()
            .Property(o => o.StreetAddress)
            .HasMaxLength(200);

        builder.Entity<Order>()
            .HasOne(o => o.PostalCode)
            .WithMany(p => p.Orders)
            .HasForeignKey(o => o.PostalCodeId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        
        // PackagePlan 1:1 Settings
        builder.Entity<PackagePlan>()
            .HasOne(p => p.Settings)
            .WithOne(s => s.PackagePlan)
            .HasForeignKey<Settings>(s => s.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);

        // PackagePlan 0..1 -> 0..* Pallet
        builder.Entity<Pallet>()
            .HasOne(p => p.PackagePlan)
            .WithMany(pp => pp.Pallets)
            .HasForeignKey(p => p.PackagePlanId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Order 1 -> 1..* Element
        builder.Entity<Element>()
            .HasOne(e => e.Order)
            .WithMany(o => o.Elements)
            .HasForeignKey(e => e.OrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
        
        // Pallet 0..1 -> 0..* Element
        builder.Entity<Element>()
            .HasOne(e => e.Pallet)
            .WithMany(p => p.Elements)
            .HasForeignKey(e => e.PalletId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);
    }
}