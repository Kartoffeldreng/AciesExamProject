using AciesExamProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AciesExamProject.Data;

public class DbInitializer
{
    public static async Task Seed(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var services = scope.ServiceProvider;

        var context = services.GetRequiredService<AppDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();


        // Runs any missing migrations automatically
        await context.Database.MigrateAsync();

        // creating roles
        string[] roles = ["Administrator", "Lagermedarbejder", "Kunde"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // defining standard user roles
        await EnsureUser(userManager, "admin@acies.dk", "Admin123!", "Administrator");
        await EnsureUser(userManager, "lager@acies.dk", "Lager123!", "Lagermedarbejder");
        await EnsureUser(userManager, "kunde@acies.dk", "Kunde123!", "Kunde");
        
        // seed standard settings
        if (!await context.Settings.AnyAsync())
        {
            context.Settings.Add(new Settings
            {
                MaxLayers = 2,
                MaxSpaces = 5,
                MaxRotatableWeight = 100.0,
                HeightWidthFactor = 0.0,
                HeightWidthFactorSingleElement = 0.0,
                MaxStackingHeight = 0.0,
                EndPlateAddition = 30.0,
                MaxElementStackingWeight = 40.0,
                AllowRotateGeometryOverMaxHeight = false
            });
            await context.SaveChangesAsync(); // gemmes i db hvis den ikke findes
        }
        
        // seed one standard active pallet
        if (!await context.Pallets.AnyAsync())
        {
            context.Pallets.Add(new Pallet
            {
                Type = "Standardpalle",
                Length = 120.0,
                Width = 80.0,
                Height = 14.4,
                Weight = 25.0,
                MaxHeight = 200.0,
                MaxWeight = 1000.0,
                ExcessLength = 0.0,
                SpecialPallet = false,
                SpaceBuffer = 0.0,
                Active = true
            });
            await context.SaveChangesAsync();
        }
    }

    private static async Task EnsureUser(
        UserManager<IdentityUser> userManager,
        string email,
        string password,
        string role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null) return;

        var user = new IdentityUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var createdResult = await userManager.CreateAsync(user, password);
        if (createdResult.Succeeded)
        {
            await userManager.AddToRoleAsync(user, role);
        }
    }

}