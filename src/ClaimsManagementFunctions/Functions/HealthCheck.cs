using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace ClaimsManagementFunctions.Functions;

// Azure Functions injects a logger whose category is the full name of this class.
public class HealthCheck(ILogger<HealthCheck> _logger)
{
    // Register Run under the function name HealthCheck.
    [Function("HealthCheck")]
    public async Task<HttpResponseData> Run(
        // GET /api/health uses the default route prefix and requires no function key.
        [HttpTrigger(
            AuthorizationLevel.Anonymous,
            "get",
            Route = "health")]
        HttpRequestData request)
    {
        // Record the invocation before building the response.
        _logger.LogInformation("Health check function executed.");

        // A 200 response reports that the function can respond without checking dependencies.
        var response = request.CreateResponse(
            HttpStatusCode.OK);

        // Write the application name, fixed status, and current UTC time as JSON.
        await response.WriteAsJsonAsync(new
        {
            application = "Claims Management",
            status = "Healthy",
            timestamp = DateTime.UtcNow
        });

        // Hand the completed response to the Functions host to send to the caller.
        return response;

    }
}