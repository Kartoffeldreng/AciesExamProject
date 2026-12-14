using AciesExamProject.Data;
using AciesExamProject.Services;
using AciesExamProject.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Login";
});

builder.Services.AddRazorPages(options => {
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AllowAnonymousToPage("/Login");
});

builder.Services.AddScoped<ElementService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<PalletService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<IPackagePlanService, PackagePlanService>();
builder.Services.AddScoped<IOptimizationAlgorithmService, OptimizationAlgorithmService>();
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IImportService, ImportService>();

var app = builder.Build();

await DbInitializer.Seed(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment()) {
    app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
