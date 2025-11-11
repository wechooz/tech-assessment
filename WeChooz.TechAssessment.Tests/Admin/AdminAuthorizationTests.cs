using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using WeChooz.TechAssessment.Web.Admin.Dto;

namespace WeChooz.TechAssessment.Tests.Admin;

public class AdminAuthorizationTests(TestWebApplicationFactory factory) : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory = factory;

    [Fact]
    public async Task SalesRoleCannotAccessCourseCrudEndpoints()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "sales");

        var response = await client.GetAsync("/_api/admin/courses");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task SalesRoleCannotAccessSessionCrudEndpoints()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "sales");

        var response = await client.GetAsync("/_api/admin/sessions");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task SalesRoleCanAccessParticipantsEndpoints()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "sales");

        var response = await client.GetAsync("/_api/admin/participants");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var participants = await response.Content.ReadFromJsonAsync<List<ParticipantAdminListItem>>();
        Assert.NotNull(participants);
        Assert.NotEmpty(participants!);
    }

    [Fact]
    public async Task SalesRoleCanViewParticipantDetail()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "sales");

        var response = await client.GetAsync("/_api/admin/participants/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var detail = await response.Content.ReadFromJsonAsync<ParticipantAdminDetail>();
        Assert.NotNull(detail);
        Assert.Equal(1, detail!.Id);
        Assert.NotEmpty(detail.Enrollments);
    }

    [Fact]
    public async Task SalesProfileExposesParticipantsOnly()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "sales");

        var profile = await GetProfileAsync(client);

        Assert.NotNull(profile);
        Assert.False(profile!.CanManageCatalog);
        Assert.False(profile.CanManageSessions);
        Assert.False(profile.CanManageTrainers);
        Assert.True(profile.CanManageParticipants);
    }

    [Fact]
    public async Task FormationProfileExposesAllCapabilities()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "formation");

        var profile = await GetProfileAsync(client);

        Assert.NotNull(profile);
        Assert.True(profile!.CanManageCatalog);
        Assert.True(profile.CanManageSessions);
        Assert.True(profile.CanManageTrainers);
        Assert.True(profile.CanManageParticipants);
    }

    [Fact]
    public async Task FormationRoleCanUpdateParticipantNote()
    {
        var client = CreateClient();
        await AuthenticateAsync(client, "formation");

        var noteResponse = await client.PutAsJsonAsync("/_api/admin/participants/1/note", new ParticipantNoteUpdateDto("Nouvelle note"));
        Assert.Equal(HttpStatusCode.NoContent, noteResponse.StatusCode);
    }

    private HttpClient CreateClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true
    });

    private static async Task AuthenticateAsync(HttpClient client, string login)
    {
        var response = await client.PostAsJsonAsync("/_api/admin/login", new { login });
        response.EnsureSuccessStatusCode();
    }

    private static async Task<AdminProfileDto?> GetProfileAsync(HttpClient client)
    {
        var response = await client.GetAsync("/_api/admin/me");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<AdminProfileDto>();
    }
}
