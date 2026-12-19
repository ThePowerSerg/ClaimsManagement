using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using ClaimsManagementFunctions.Models;
using Microsoft.AspNetCore.Mvc;
using ClaimsManagementFunctions.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace ClaimsManagementFunctions.Functions;

public class GetClaims
{
    private readonly ClaimsDbContext _context;

    public GetClaims(ClaimsDbContext context)
    {
        _context = context;
    }

    [Function("GetClaims")]
    public async Task<IActionResult> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "claims")]
        HttpRequest request,
        CancellationToken cancellationToken)
    {
        var claims = await _context.Claims
            .AsNoTracking()
            .OrderBy(c => c.Id)
            .ToListAsync(cancellationToken);

        return new OkObjectResult(claims);
    }
}