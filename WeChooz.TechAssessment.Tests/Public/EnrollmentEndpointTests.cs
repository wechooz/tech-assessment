using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

namespace WeChooz.TechAssessment.Tests.Public;

public class EnrollmentEndpointTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public EnrollmentEndpointTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Enroll_ReturnsConflict_WhenAlreadyEnrolled()
    {
        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEnrollmentRepository>();
                services.AddSingleton<IEnrollmentRepository>(new StubEnrollmentRepository(EnrollmentStatus.AlreadyEnrolled));
            });
        });

        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/_api/public/sessions/1/enroll", BuildRequest());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Inscription dupliquée", problem?.Title);
    }

    [Fact]
    public async Task Enroll_ReturnsConflict_WhenCapacityReached()
    {
        using var factory = _factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IEnrollmentRepository>();
                services.AddSingleton<IEnrollmentRepository>(new StubEnrollmentRepository(EnrollmentStatus.NoSeatsAvailable));
            });
        });

        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/_api/public/sessions/1/enroll", BuildRequest());

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Capacité atteinte", problem?.Title);
    }

    private static object BuildRequest() => new
    {
        firstName = "Alice",
        lastName = "Martin",
        email = "alice@example.com",
        companyName = "ACME"
    };

    private sealed class StubEnrollmentRepository : IEnrollmentRepository
    {
        private readonly EnrollmentStatus _status;

        public StubEnrollmentRepository(EnrollmentStatus status)
        {
            _status = status;
        }

        public Task<EnrollmentOperationResult> EnrollAsync(int sessionId, EnrollmentRequestData request, CancellationToken cancellationToken)
            => Task.FromResult(new EnrollmentOperationResult(_status, 1, 0));
    }
}
