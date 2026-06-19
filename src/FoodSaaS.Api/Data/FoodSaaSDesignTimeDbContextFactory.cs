using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FoodSaaS.Api.Data;

public sealed class FoodSaaSDesignTimeDbContextFactory : IDesignTimeDbContextFactory<FoodSaaSDbContext>
{
    public FoodSaaSDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("FoodDb")
            ?? throw new InvalidOperationException("Connection string 'FoodDb' is missing.");

        var options = new DbContextOptionsBuilder<FoodSaaSDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new FoodSaaSDbContext(options);
    }
}
