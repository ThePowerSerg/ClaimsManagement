using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using ClaimsManagementFunctions.Models;

namespace ClaimsManagement.Functions.Functions;

public class GetClaimById
{
    [Function("GetClaimById")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "claims/{id:int}")]
        HttpRequestData request,
        int id)
    {
        var claim = new Claim
        {
            Id = 1,
            ClaimantName = "Sample Claimant A",
            Amount = 4500,
            Status = "Pending"
        };

        if (claim.Id != id)
        {
            return request.CreateResponse(
                HttpStatusCode.NotFound);
        }

        var response = request.CreateResponse(
            HttpStatusCode.OK);

        await response.WriteAsJsonAsync(claim);

        return response;
    }
}