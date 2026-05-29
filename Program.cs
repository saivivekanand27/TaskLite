using Microsoft.EntityFrameworkCore;
using TaskLite.Data;

// ================================================================
// TaskLite — Program.cs
// Configures services, middleware pipeline, and starts the app.
// ================================================================

var builder = WebApplication.CreateBuilder(args);

// 1. Register MVC services (controllers + Razor views).
builder.Services.AddControllersWithViews();

// 2. Register Entity Framework Core with SQLite.
//    Connection string comes from appsettings.json → ConnectionStrings:DefaultConnection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=tasklite.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

var app = builder.Build();

// 3. Middleware pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();

    // Seed the database with sample data on first run.
    SeedData.Initialize(app.Services);
}

app.UseStaticFiles();
app.UseRouting();

// 4. Default route: HomeController → Index action.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 5. Start the application.
app.Run();
