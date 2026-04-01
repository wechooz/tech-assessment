using WeChooz.TechAssessment.Core.Domain.Enums;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Tests;

public class SessionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task<CoursResponse> CreateCoursAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Cours pour sessions",
            Chapo: "Chapo",
            Description: "Description",
            Duree: 3,
            PopulationCible: PopulationCible.EluCSE,
            CapaciteMaximale: 5,
            FormateurNom: "Dupont",
            FormateurPrenom: "Marie"
        ));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CoursResponse>())!;
    }

    private async Task<SessionResponse> CreateSessionAsync(HttpClient client, Guid coursId)
    {
        var response = await client.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: coursId,
            DateDebut: DateTime.UtcNow.AddDays(30),
            ModeDelivrance: ModeDelivrance.Presentiel
        ));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<SessionResponse>())!;
    }

    // ── GET /sessions ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetSessions_Authenticated_Returns200()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.GetAsync("/_api/sessions");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetSessions_AfterCreation_AppearsInList()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);
        var session = await CreateSessionAsync(client, cours.Id);

        var response = await client.GetAsync("/_api/sessions");
        var list = await response.Content.ReadFromJsonAsync<SessionResponse[]>();

        Assert.NotNull(list);
        Assert.Contains(list, s => s.Id == session.Id);
    }

    // ── GET /sessions/{id} ────────────────────────────────────────────────────

    [Fact]
    public async Task GetSessionById_ExistingId_Returns200WithCoursDenormalized()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);
        var session = await CreateSessionAsync(client, cours.Id);

        var response = await client.GetAsync($"/_api/sessions/{session.Id}");
        var result = await response.Content.ReadFromJsonAsync<SessionResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(session.Id, result!.Id);
        Assert.Equal(cours.Id, result.CoursId);
        Assert.Equal("Cours pour sessions", result.CoursNom);
        Assert.Equal(3, result.CoursDuree);
        Assert.Equal(5, result.CoursCapaciteMaximale);
        Assert.Equal(5, result.PlacesRestantes);
        Assert.Equal(0, result.NombreParticipants);
    }

    [Fact]
    public async Task GetSessionById_UnknownId_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.GetAsync($"/_api/sessions/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── POST /sessions ────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateSession_FormationRole_Returns201()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);

        var response = await client.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: cours.Id,
            DateDebut: DateTime.UtcNow.AddDays(14),
            ModeDelivrance: ModeDelivrance.ADistance
        ));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var session = await response.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.Equal(cours.Id, session!.CoursId);
        Assert.Equal((int)ModeDelivrance.ADistance, (int)session.ModeDelivrance);
    }

    [Fact]
    public async Task CreateSession_UnknownCours_Returns400()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: Guid.NewGuid(),
            DateDebut: DateTime.UtcNow.AddDays(14),
            ModeDelivrance: ModeDelivrance.Presentiel
        ));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ── PUT /sessions/{id} ────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateSession_FormationRole_Returns204AndPersists()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);
        var session = await CreateSessionAsync(client, cours.Id);

        var newDate = DateTime.UtcNow.AddDays(60).Date;
        var putResponse = await client.PutAsJsonAsync($"/_api/sessions/{session.Id}", new UpdateSessionRequest(
            CoursId: cours.Id,
            DateDebut: newDate,
            ModeDelivrance: ModeDelivrance.ADistance
        ));
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await client.GetAsync($"/_api/sessions/{session.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<SessionResponse>();
        Assert.Equal((int)ModeDelivrance.ADistance, (int)updated!.ModeDelivrance);
    }

    [Fact]
    public async Task UpdateSession_UnknownId_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);
        var response = await client.PutAsJsonAsync($"/_api/sessions/{Guid.NewGuid()}", new UpdateSessionRequest(
            CoursId: cours.Id,
            DateDebut: DateTime.UtcNow.AddDays(10),
            ModeDelivrance: ModeDelivrance.Presentiel
        ));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── DELETE /sessions/{id} ─────────────────────────────────────────────────

    [Fact]
    public async Task DeleteSession_FormationRole_Returns204AndRemoves()
    {
        var client = factory.CreateClientAs("formation");
        var cours = await CreateCoursAsync(client);
        var session = await CreateSessionAsync(client, cours.Id);

        var deleteResponse = await client.DeleteAsync($"/_api/sessions/{session.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await client.GetAsync($"/_api/sessions/{session.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
