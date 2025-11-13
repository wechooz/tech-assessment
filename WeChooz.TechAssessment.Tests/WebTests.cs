namespace WeChooz.TechAssessment.Tests
{
    public class WebTests
    {
        [Fact]
        public async Task GetWebResourceRootReturnsOkStatusCode()
        {
            var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.WeChooz_TechAssessment_AppHost>();
            appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
            {
                clientBuilder.AddStandardResilienceHandler();
            });

            await using var app = await appHost.BuildAsync();
            var resourceNotificationService = app.Services.GetRequiredService<ResourceNotificationService>();
            await app.StartAsync();

            var httpClient = app.CreateHttpClient("webfrontend");
            await resourceNotificationService.WaitForResourceAsync("webfrontend", KnownResourceStates.Running).WaitAsync(TimeSpan.FromSeconds(30));
            var response = await httpClient.GetAsync("/");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}
