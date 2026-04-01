using WeChooz.TechAssessment.Core.Domain.Enums;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Tests;

public class CoursTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private static CreateCoursRequest SampleCreateRequest(string nom = "Formation Test") => new(
        Nom: nom,
        Chapo: "Description courte de test",
        Description: "## Description\n\nTexte en markdown.",
        Duree: 3,
        PopulationCible: PopulationCible.EluCSE,
        CapaciteMaximale: 10,
        FormateurNom: "Dupont",
        FormateurPrenom: "Marie"
    );

    private async Task<CoursResponse> CreateCoursAsync(HttpClient client, string nom = "Formation Test")
    {
        var response = await client.PostAsJsonAsync("/_api/cours", SampleCreateRequest(nom));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<CoursResponse>())!;
    }

    // ── GET /cours ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetCours_Authenticated_Returns200()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.GetAsync("/_api/cours");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetCours_CreatedItems_AppearsInList()
    {
        var client = factory.CreateClientAs("formation");
        await CreateCoursAsync(client, "Formation Liste Test");

        var response = await client.GetAsync("/_api/cours");
        var list = await response.Content.ReadFromJsonAsync<CoursResponse[]>();

        Assert.NotNull(list);
        Assert.Contains(list, c => c.Nom == "Formation Liste Test");
    }

    // ── GET /cours/{id} ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetCoursById_ExistingId_Returns200WithData()
    {
        var client = factory.CreateClientAs("formation");
        var created = await CreateCoursAsync(client);

        var response = await client.GetAsync($"/_api/cours/{created.Id}");
        var cours = await response.Content.ReadFromJsonAsync<CoursResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created.Id, cours!.Id);
        Assert.Equal("Formation Test", cours.Nom);
        Assert.Equal(3, cours.Duree);
        Assert.Equal((int)PopulationCible.EluCSE, (int)cours.PopulationCible);
    }

    [Fact]
    public async Task GetCoursById_UnknownId_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.GetAsync($"/_api/cours/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── POST /cours ───────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateCours_FormationRole_Returns201WithLocation()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.PostAsJsonAsync("/_api/cours", SampleCreateRequest("Nouveau cours"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<CoursResponse>();
        Assert.Equal("Nouveau cours", created!.Nom);
        Assert.NotEqual(Guid.Empty, created.Id);
    }

    [Fact]
    public async Task CreateCours_EmptyNom_Returns400()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.PostAsJsonAsync("/_api/cours", SampleCreateRequest(""));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // ── PUT /cours/{id} ───────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateCours_FormationRole_Returns204AndPersists()
    {
        var client = factory.CreateClientAs("formation");
        var created = await CreateCoursAsync(client);

        var updateRequest = new UpdateCoursRequest(
            Nom: "Cours modifié",
            Chapo: "Nouveau chapo",
            Description: "Nouvelle description",
            Duree: 5,
            PopulationCible: PopulationCible.PresidentCSE,
            CapaciteMaximale: 8,
            FormateurNom: "Martin",
            FormateurPrenom: "Jean"
        );

        var putResponse = await client.PutAsJsonAsync($"/_api/cours/{created.Id}", updateRequest);
        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await client.GetAsync($"/_api/cours/{created.Id}");
        var updated = await getResponse.Content.ReadFromJsonAsync<CoursResponse>();
        Assert.Equal("Cours modifié", updated!.Nom);
        Assert.Equal(5, updated.Duree);
    }

    [Fact]
    public async Task UpdateCours_UnknownId_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.PutAsJsonAsync($"/_api/cours/{Guid.NewGuid()}", SampleCreateRequest());
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── DELETE /cours/{id} ────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteCours_FormationRole_Returns204AndRemoves()
    {
        var client = factory.CreateClientAs("formation");
        var created = await CreateCoursAsync(client);

        var deleteResponse = await client.DeleteAsync($"/_api/cours/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await client.GetAsync($"/_api/cours/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteCours_UnknownId_Returns404()
    {
        var client = factory.CreateClientAs("formation");
        var response = await client.DeleteAsync($"/_api/cours/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
