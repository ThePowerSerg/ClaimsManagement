using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using ClaimsManagementFunctions.Models;

namespace ClaimsManagementFunctions.Functions;

public class GetClaims(ILogger<GetClaims> logger)
{
    private readonly ILogger<GetClaims> _logger = logger;

    [Function("GetClaims")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "claims")]
        HttpRequestData request)
    {
        _logger.LogInformation("Retrieving claims.");

        var claims = new List<Claim>
        {
            new()
            {
                Id = 1,
                ClaimantName = "Sample Claimant A",
                Description = "Property damage",
                Amount = 4500,
                Status = "Pending"
            },
            new()
            {
                Id = 2,
                ClaimantName = "Sample Claimant B",
                Description = "Vehicle damage",
                Amount = 7250,
                Status = "Approved"
            }
        };

        var response = request.CreateResponse(
            HttpStatusCode.OK);

        await response.WriteAsJsonAsync(claims);

        return response;
    }
}