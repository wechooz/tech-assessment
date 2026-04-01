using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Web.Cours;

public static class CoursEndpoints
{
    public static IEndpointRouteBuilder MapCoursEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("_api/cours").RequireAuthorization();

        group.MapGet("", async (ICoursRepository repo, CancellationToken ct) =>
            Results.Ok((await repo.GetAllAsync(ct)).Select(ToResponse)));

        group.MapGet("{id:guid}", async (Guid id, ICoursRepository repo, CancellationToken ct) =>
        {
            var cours = await repo.GetByIdAsync(id, ct);
            return cours is null ? Results.NotFound() : Results.Ok(ToResponse(cours));
        });

        group.MapPost("", async (CreateCoursRequest req, ICoursRepository repo, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Nom))
                return Results.BadRequest("Le nom est obligatoire.");

            var cours = new Core.Domain.Entities.Cours
            {
                Nom = req.Nom.Trim(), Chapo = req.Chapo.Trim(), Description = req.Description.Trim(),
                Duree = req.Duree, PopulationCible = req.PopulationCible,
                CapaciteMaximale = req.CapaciteMaximale,
                FormateurNom = req.FormateurNom.Trim(), FormateurPrenom = req.FormateurPrenom.Trim()
            };
            await repo.AddAsync(cours, ct);
            return Results.Created($"/_api/cours/{cours.Id}", ToResponse(cours));
        }).RequireAuthorization("Formation");

        group.MapPut("{id:guid}", async (Guid id, UpdateCoursRequest req, ICoursRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetByIdAsync(id, ct);
            if (existing is null) return Results.NotFound();

            existing.Nom = req.Nom.Trim(); existing.Chapo = req.Chapo.Trim();
            existing.Description = req.Description.Trim(); existing.Duree = req.Duree;
            existing.PopulationCible = req.PopulationCible; existing.CapaciteMaximale = req.CapaciteMaximale;
            existing.FormateurNom = req.FormateurNom.Trim(); existing.FormateurPrenom = req.FormateurPrenom.Trim();

            await repo.UpdateAsync(existing, ct);
            return Results.NoContent();
        }).RequireAuthorization("Formation");

        group.MapDelete("{id:guid}", async (Guid id, ICoursRepository repo, CancellationToken ct) =>
        {
            if (await repo.GetByIdAsync(id, ct) is null) return Results.NotFound();
            await repo.DeleteAsync(id, ct);
            return Results.NoContent();
        }).RequireAuthorization("Formation");

        return app;
    }

    private static CoursResponse ToResponse(Core.Domain.Entities.Cours c) =>
        new(c.Id, c.Nom, c.Chapo, c.Description, c.Duree, c.PopulationCible, c.CapaciteMaximale, c.FormateurNom, c.FormateurPrenom);
}
