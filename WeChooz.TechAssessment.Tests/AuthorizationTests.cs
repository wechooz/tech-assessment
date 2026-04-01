using WeChooz.TechAssessment.Core.Domain.Enums;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Tests;

/// <summary>
/// Verifies that unauthenticated requests and requests with wrong roles
/// are correctly rejected across all API resources.
/// </summary>
public class AuthorizationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // ── Unauthenticated → 401 ─────────────────────────────────────────────────

    [Fact]
    public async Task GetCours_Unauthenticated_Returns401()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/_api/cours");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetSessions_Unauthenticated_Returns401()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/_api/sessions");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetMe_Unauthenticated_Returns401()
    {
        var client = factory.CreateClient();
        var response = await client.GetAsync("/_api/admin/me");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ── Sales role cannot create/update/delete cours or sessions → 403 ────────

    [Fact]
    public async Task CreateCours_SalesRole_Returns403()
    {
        var client = factory.CreateClientAs("sales");
        var response = await client.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Test", Chapo: "C", Description: "D", Duree: 1,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCours_SalesRole_Returns403()
    {
        // Create the cours first as formation
        var formationClient = factory.CreateClientAs("formation");
        var created = await (await formationClient.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Test", Chapo: "C", Description: "D", Duree: 1,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ))).Content.ReadFromJsonAsync<CoursResponse>();

        var salesClient = factory.CreateClientAs("sales");
        var response = await salesClient.PutAsJsonAsync($"/_api/cours/{created!.Id}", new UpdateCoursRequest(
            Nom: "Updated", Chapo: "C", Description: "D", Duree: 2,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteCours_SalesRole_Returns403()
    {
        var formationClient = factory.CreateClientAs("formation");
        var created = await (await formationClient.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Test", Chapo: "C", Description: "D", Duree: 1,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ))).Content.ReadFromJsonAsync<CoursResponse>();

        var salesClient = factory.CreateClientAs("sales");
        var response = await salesClient.DeleteAsync($"/_api/cours/{created!.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateSession_SalesRole_Returns403()
    {
        var formationClient = factory.CreateClientAs("formation");
        var cours = await (await formationClient.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Test", Chapo: "C", Description: "D", Duree: 1,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ))).Content.ReadFromJsonAsync<CoursResponse>();

        var salesClient = factory.CreateClientAs("sales");
        var response = await salesClient.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: cours!.Id,
            DateDebut: DateTime.UtcNow.AddDays(30),
            ModeDelivrance: ModeDelivrance.Presentiel
        ));
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task DeleteSession_SalesRole_Returns403()
    {
        var formationClient = factory.CreateClientAs("formation");
        var cours = await (await formationClient.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Test", Chapo: "C", Description: "D", Duree: 1,
            PopulationCible: PopulationCible.EluCSE, CapaciteMaximale: 5,
            FormateurNom: "F", FormateurPrenom: "G"
        ))).Content.ReadFromJsonAsync<CoursResponse>();

        var session = await (await formationClient.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: cours!.Id,
            DateDebut: DateTime.UtcNow.AddDays(30),
            ModeDelivrance: ModeDelivrance.Presentiel
        ))).Content.ReadFromJsonAsync<SessionResponse>();

        var salesClient = factory.CreateClientAs("sales");
        var response = await salesClient.DeleteAsync($"/_api/sessions/{session!.Id}");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ── Sales can read cours, sessions and manage participants → 200/201 ──────

    [Fact]
    public async Task GetCours_SalesRole_Returns200()
    {
        var client = factory.CreateClientAs("sales");
        var response = await client.GetAsync("/_api/cours");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetSessions_SalesRole_Returns200()
    {
        var client = factory.CreateClientAs("sales");
        var response = await client.GetAsync("/_api/sessions");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
