using WeChooz.TechAssessment.Core.Domain.Enums;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Tests;

public class ParticipantsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task<SessionResponse> CreateSessionAsync(HttpClient client, int capacite = 3)
    {
        var coursResp = await client.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: "Cours participants",
            Chapo: "Chapo",
            Description: "Desc",
            Duree: 1,
            PopulationCible: PopulationCible.EluCSE,
            CapaciteMaximale: capacite,
            FormateurNom: "Test",
            FormateurPrenom: "Formateur"
        ));
        coursResp.EnsureSuccessStatusCode();
        var cours = (await coursResp.Content.ReadFromJsonAsync<CoursResponse>())!;

        var sessionResp = await client.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: cours.Id,
            DateDebut: DateTime.UtcNow.AddDays(30),
            ModeDelivrance: ModeDelivrance.Presentiel
        ));
        sessionResp.EnsureSuccessStatusCode();
        return (await sessionResp.Content.ReadFromJsonAsync<SessionResponse>())!;
    }

    private async Task<ParticipantResponse> AddParticipantAsync(HttpClient client, Guid sessionId, string email)
    {
        var response = await client.PostAsJsonAsync(
            $"/_api/sessions/{sessionId}/participants",
            new AddParticipantRequest(Nom: "Leclerc", Prenom: "Alice", Email: email, NomEntreprise: "Demo SA")
        );
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ParticipantResponse>())!;
    }

    // ── GET /sessions/{id}/participants ───────────────────────────────────────

    [Fact]
    public async Task GetParticipants_EmptySession_ReturnsEmptyList()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);

        var response = await client.GetAsync($"/_api/sessions/{session.Id}/participants");
        var list = await response.Content.ReadFromJsonAsync<ParticipantResponse[]>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(list!);
    }

    [Fact]
    public async Task GetParticipants_AfterAdd_ReturnsParticipant()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);
        var participant = await AddParticipantAsync(client, session.Id, "test@example.com");

        var response = await client.GetAsync($"/_api/sessions/{session.Id}/participants");
        var list = await response.Content.ReadFromJsonAsync<ParticipantResponse[]>();

        Assert.Single(list!);
        Assert.Equal(participant.Id, list![0].Id);
    }

    // ── POST /sessions/{id}/participants ──────────────────────────────────────

    [Fact]
    public async Task AddParticipant_ValidData_Returns201()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);

        var response = await client.PostAsJsonAsync(
            $"/_api/sessions/{session.Id}/participants",
            new AddParticipantRequest(
                Nom: "Nohra",
                Prenom: "Patrick",
                Email: "p.nohra@company.fr",
                NomEntreprise: "Société Saint-Vincent-de-Paul"
            )
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var participant = await response.Content.ReadFromJsonAsync<ParticipantResponse>();
        Assert.Equal("Nohra", participant!.Nom);
        Assert.Equal("p.nohra@company.fr", participant.Email);
        Assert.NotEqual(Guid.Empty, participant.Id);
    }

    [Fact]
    public async Task AddParticipant_SalesRole_Returns201()
    {
        var formationClient = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(formationClient);

        var salesClient = factory.CreateClientAs("sales");
        var response = await salesClient.PostAsJsonAsync(
            $"/_api/sessions/{session.Id}/participants",
            new AddParticipantRequest("Brenguier", "Olivier", "o.brenguier@studio.fr", "Studio Rouchon")
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task AddParticipant_SessionFull_Returns400()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client, capacite: 1);

        // Fill the session
        await AddParticipantAsync(client, session.Id, "first@example.com");

        // Try to add one more
        var response = await client.PostAsJsonAsync(
            $"/_api/sessions/{session.Id}/participants",
            new AddParticipantRequest("Extra", "Person", "extra@example.com", "Company")
        );
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddParticipant_MissingEmail_Returns400()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);

        var response = await client.PostAsJsonAsync(
            $"/_api/sessions/{session.Id}/participants",
            new AddParticipantRequest("Nom", "Prenom", "", "Company")
        );
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddParticipant_UnknownSession_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.PostAsJsonAsync(
            $"/_api/sessions/{Guid.NewGuid()}/participants",
            new AddParticipantRequest("Nom", "Prenom", "mail@example.com", "Company")
        );
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── PUT /sessions/{id}/participants/{pid} ─────────────────────────────────

    [Fact]
    public async Task UpdateParticipant_ValidData_Returns204AndPersists()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);
        var participant = await AddParticipantAsync(client, session.Id, "update@example.com");

        var putResponse = await client.PutAsJsonAsync(
            $"/_api/sessions/{session.Id}/participants/{participant.Id}",
            new UpdateParticipantRequest("NomModifié", "PrenomModifié", "new@example.com", "Nouvelle Société")
        );
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var listResponse = await client.GetAsync($"/_api/sessions/{session.Id}/participants");
        var list = await listResponse.Content.ReadFromJsonAsync<ParticipantResponse[]>();

        var updated = Assert.Single(list!);
        Assert.Equal("NomModifié", updated.Nom);
        Assert.Equal("new@example.com", updated.Email);
    }

    [Fact]
    public async Task UpdateParticipant_WrongSession_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);
        var participant = await AddParticipantAsync(client, session.Id, "wrong@example.com");

        var response = await client.PutAsJsonAsync(
            $"/_api/sessions/{Guid.NewGuid()}/participants/{participant.Id}",
            new UpdateParticipantRequest("A", "B", "c@d.fr", "E")
        );
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── DELETE /sessions/{id}/participants/{pid} ──────────────────────────────

    [Fact]
    public async Task DeleteParticipant_ValidRequest_Returns204AndRemoves()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client);
        var participant = await AddParticipantAsync(client, session.Id, "delete@example.com");

        var deleteResponse = await client.DeleteAsync(
            $"/_api/sessions/{session.Id}/participants/{participant.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var list = await (await client.GetAsync($"/_api/sessions/{session.Id}/participants"))
            .Content.ReadFromJsonAsync<ParticipantResponse[]>();
        Assert.Empty(list!);
    }

    [Fact]
    public async Task PlacesRestantes_DecreasesAfterAdd_AndIncreasesAfterDelete()
    {
        var client = factory.CreateClientAs("formation");
        var session = await CreateSessionAsync(client, capacite: 3);

        var before = (await (await client.GetAsync($"/_api/sessions/{session.Id}"))
            .Content.ReadFromJsonAsync<SessionResponse>())!;
        Assert.Equal(3, before.PlacesRestantes);
        Assert.Equal(0, before.NombreParticipants);

        var participant = await AddParticipantAsync(client, session.Id, "places@example.com");

        var after = (await (await client.GetAsync($"/_api/sessions/{session.Id}"))
            .Content.ReadFromJsonAsync<SessionResponse>())!;
        Assert.Equal(2, after.PlacesRestantes);
        Assert.Equal(1, after.NombreParticipants);

        await client.DeleteAsync($"/_api/sessions/{session.Id}/participants/{participant.Id}");

        var restored = (await (await client.GetAsync($"/_api/sessions/{session.Id}"))
            .Content.ReadFromJsonAsync<SessionResponse>())!;
        Assert.Equal(3, restored.PlacesRestantes);
        Assert.Equal(0, restored.NombreParticipants);
    }
}
