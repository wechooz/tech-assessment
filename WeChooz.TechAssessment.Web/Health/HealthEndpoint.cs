using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;

namespace WeChooz.TechAssessment.Web.Health;

[Route("_api/health")]
public class HealthEndpoint : EndpointBaseAsync
    .WithoutRequest
    .WithActionResult<HealthResponse>
{
    [HttpGet]
    public override Task<ActionResult<HealthResponse>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var response = new HealthResponse("Healthy", DateTime.UtcNow);
        return Task.FromResult<ActionResult<HealthResponse>>(Ok(response));
    }
}

public record HealthResponse(string Status, DateTime Timestamp);
