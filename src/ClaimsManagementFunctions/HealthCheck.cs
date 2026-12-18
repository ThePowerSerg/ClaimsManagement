using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace ClaimsManagement.Functions;

public class HealthCheck
{
    private readonly ILogger<HealthCheck> _logger;

    public HealthCheck(ILogger<HealthCheck> logger)
    {
        _logger = logger;
    }

    [Function("HealthCheck")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "health")]
        HttpRequestData request)
    {
        _logger.LogInformation(
            "Health check function executed.");

        var response = request.CreateResponse(
            HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            application = "Claims Management",
            status = "Healthy",
            timestamp = DateTime.UtcNow
        });

        return response;
    }
}