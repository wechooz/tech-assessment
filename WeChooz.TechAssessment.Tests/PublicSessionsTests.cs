using WeChooz.TechAssessment.Core.Domain.Enums;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Tests;

public class PublicSessionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private async Task<SessionResponse> CreateSessionAsync(
        HttpClient formationClient,
        string coursNom,
        PopulationCible population,
        ModeDelivrance mode,
        DateTime dateDebut,
        int capaciteMax = 5)
    {
        var coursResponse = await formationClient.PostAsJsonAsync("/_api/cours", new CreateCoursRequest(
            Nom: coursNom,
            Chapo: $"Chapo {coursNom}",
            Description: $"## Programme {coursNom}\n\nDescription markdown.",
            Duree: 2,
            PopulationCible: population,
            CapaciteMaximale: capaciteMax,
            FormateurNom: "Dupont",
            FormateurPrenom: "Alex"
        ));
        coursResponse.EnsureSuccessStatusCode();
        var cours = (await coursResponse.Content.ReadFromJsonAsync<CoursResponse>())!;

        var sessionResponse = await formationClient.PostAsJsonAsync("/_api/sessions", new CreateSessionRequest(
            CoursId: cours.Id,
            DateDebut: dateDebut,
            ModeDelivrance: mode
        ));
        sessionResponse.EnsureSuccessStatusCode();
        return (await sessionResponse.Content.ReadFromJsonAsync<SessionResponse>())!;
    }

    private static Task<HttpResponseMessage> AddParticipantAsync(HttpClient formationClient, Guid sessionId, string email)
        => formationClient.PostAsJsonAsync(
            $"/_api/sessions/{sessionId}/participants",
            new AddParticipantRequest("Nom", "Prenom", email, "Entreprise")
        );

    [Fact]
    public async Task GetPublicSessions_Anonymous_Returns200()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/_api/public/sessions");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetPublicSessions_FullSession_IsNotReturned()
    {
        var formationClient = factory.CreateClientAs("formation");
        var openSession = await CreateSessionAsync(
            formationClient,
            coursNom: "Ouverte",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.AddDays(20),
            capaciteMax: 2);

        var fullSession = await CreateSessionAsync(
            formationClient,
            coursNom: "Complete",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.AddDays(25),
            capaciteMax: 1);

        var addResponse = await AddParticipantAsync(formationClient, fullSession.Id, "full@example.com");
        addResponse.EnsureSuccessStatusCode();

        var publicClient = factory.CreateClient();
        var response = await publicClient.GetAsync("/_api/public/sessions");
        var list = await response.Content.ReadFromJsonAsync<PublicSessionResponse[]>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(list);
        Assert.Contains(list, s => s.Id == openSession.Id);
        Assert.DoesNotContain(list, s => s.Id == fullSession.Id);
    }

    [Fact]
    public async Task GetPublicSessions_FilterByPopulationAndMode_ReturnsMatchingSessions()
    {
        var formationClient = factory.CreateClientAs("formation");
        var expected = await CreateSessionAsync(
            formationClient,
            coursNom: "Filtre Cible",
            population: PopulationCible.PresidentCSE,
            mode: ModeDelivrance.ADistance,
            dateDebut: DateTime.UtcNow.AddDays(12));

        await CreateSessionAsync(
            formationClient,
            coursNom: "Autre Population",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.ADistance,
            dateDebut: DateTime.UtcNow.AddDays(12));

        await CreateSessionAsync(
            formationClient,
            coursNom: "Autre Mode",
            population: PopulationCible.PresidentCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.AddDays(12));

        var publicClient = factory.CreateClient();
        var response = await publicClient.GetAsync("/_api/public/sessions?populationCible=PresidentCSE&modeDelivrance=ADistance");
        var list = await response.Content.ReadFromJsonAsync<PublicSessionResponse[]>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(list);
        Assert.Contains(list, s => s.Id == expected.Id);
        Assert.All(list, s =>
        {
            Assert.Equal(PopulationCible.PresidentCSE, s.CoursPopulationCible);
            Assert.Equal(ModeDelivrance.ADistance, s.ModeDelivrance);
        });
    }

    [Fact]
    public async Task GetPublicSessions_FilterByDateRange_ReturnsOnlySessionsInRange()
    {
        var formationClient = factory.CreateClientAs("formation");
        var inRange = await CreateSessionAsync(
            formationClient,
            coursNom: "Dans la plage",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.Date.AddDays(10));

        await CreateSessionAsync(
            formationClient,
            coursNom: "Hors plage",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.Date.AddDays(45));

        var from = DateTime.UtcNow.Date.AddDays(7).ToString("yyyy-MM-dd");
        var to = DateTime.UtcNow.Date.AddDays(20).ToString("yyyy-MM-dd");

        var publicClient = factory.CreateClient();
        var response = await publicClient.GetAsync($"/_api/public/sessions?startFrom={from}&startTo={to}");
        var list = await response.Content.ReadFromJsonAsync<PublicSessionResponse[]>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(list);
        Assert.Contains(list, s => s.Id == inRange.Id);
        Assert.All(list, s =>
            Assert.InRange(s.DateDebut.Date, DateTime.Parse(from).Date, DateTime.Parse(to).Date));
    }

    [Fact]
    public async Task GetPublicSessionById_ExistingOpenSession_Returns200WithCoursDescription()
    {
        var formationClient = factory.CreateClientAs("formation");
        var created = await CreateSessionAsync(
            formationClient,
            coursNom: "Detail Session",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.AddDays(18));

        var publicClient = factory.CreateClient();
        var response = await publicClient.GetAsync($"/_api/public/sessions/{created.Id}");
        var payload = await response.Content.ReadFromJsonAsync<PublicSessionResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(payload);
        Assert.Equal(created.Id, payload!.Id);
        Assert.Equal("Detail Session", payload.CoursNom);
        Assert.Contains("Programme", payload.CoursDescription);
        Assert.Equal(PopulationCible.EluCSE, payload.CoursPopulationCible);
        Assert.Equal(ModeDelivrance.Presentiel, payload.ModeDelivrance);
    }

    [Fact]
    public async Task GetPublicSessionById_FullOrUnknownSession_Returns404()
    {
        var formationClient = factory.CreateClientAs("formation");
        var fullSession = await CreateSessionAsync(
            formationClient,
            coursNom: "Session Pleine",
            population: PopulationCible.EluCSE,
            mode: ModeDelivrance.Presentiel,
            dateDebut: DateTime.UtcNow.AddDays(14),
            capaciteMax: 1);

        var addResponse = await AddParticipantAsync(formationClient, fullSession.Id, "full-id@example.com");
        addResponse.EnsureSuccessStatusCode();

        var publicClient = factory.CreateClient();

        var fullResponse = await publicClient.GetAsync($"/_api/public/sessions/{fullSession.Id}");
        var unknownResponse = await publicClient.GetAsync($"/_api/public/sessions/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, fullResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownResponse.StatusCode);
    }
}
