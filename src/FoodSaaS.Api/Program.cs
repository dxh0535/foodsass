using FoodSaaS.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<FoodSaaSDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("FoodDb")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (args.Contains("--migrate", StringComparer.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FoodSaaSDbContext>();
    await db.Database.MigrateAsync();
    return;
}

app.MapGet("/health", () => Results.Ok(new
{
    Service = "FoodSaaS.Api",
    Status = "Healthy",
    Time = DateTimeOffset.UtcNow
}))
.WithName("Health");

app.MapGet("/health/db", async (FoodSaaSDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok(new { Database = "food", Status = "Connected" })
        : Results.Problem("Database connection failed"))
    .WithName("DatabaseHealth");

app.Run();
