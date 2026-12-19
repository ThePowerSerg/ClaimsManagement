using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
namespace ClaimsManagementFunctions.Data;

public class ClaimsDbContextFactory
    : IDesignTimeDbContextFactory<ClaimsDbContext>
{
    public ClaimsDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("local.settings.json")
            .Build();

        var connectionString =
            configuration["Values:SqlConnectionString"]
            ?? throw new InvalidOperationException(
                "SQL connection string is missing.");

        var optionsBuilder =
            new DbContextOptionsBuilder<ClaimsDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new ClaimsDbContext(optionsBuilder.Options);
    }
}