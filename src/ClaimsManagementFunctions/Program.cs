using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ClaimsManagementFunctions.Data;
using Microsoft.EntityFrameworkCore;


var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

var connectionString =
    builder.Configuration["SqlConnectionString"]
    ?? throw new InvalidOperationException(
        "SQL connection string is missing.");

builder.Services.AddDbContext<ClaimsDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Build().Run();
