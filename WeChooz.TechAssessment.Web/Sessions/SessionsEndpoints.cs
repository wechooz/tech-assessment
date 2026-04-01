using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Web.Sessions;

public static class SessionsEndpoints
{
    public static IEndpointRouteBuilder MapSessionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("_api/sessions").RequireAuthorization();

        group.MapGet("", async (ISessionRepository repo, CancellationToken ct) =>
            Results.Ok((await repo.GetAllAsync(ct)).Select(ToResponse)));

        group.MapGet("{id:guid}", async (Guid id, ISessionRepository repo, CancellationToken ct) =>
        {
            var session = await repo.GetByIdWithParticipantsAsync(id, ct);
            return session is null ? Results.NotFound() : Results.Ok(ToResponse(session));
        });

        group.MapPost("", async (CreateSessionRequest req, ISessionRepository sessionRepo, ICoursRepository coursRepo, CancellationToken ct) =>
        {
            var cours = await coursRepo.GetByIdAsync(req.CoursId, ct);
            if (cours is null) return Results.BadRequest("Cours introuvable.");

            var session = new Core.Domain.Entities.Session
            {
                CoursId = req.CoursId, DateDebut = req.DateDebut, ModeDelivrance = req.ModeDelivrance
            };
            await sessionRepo.AddAsync(session, ct);
            return Results.Created($"/_api/sessions/{session.Id}", new SessionResponse(
                session.Id, session.CoursId, cours.Nom, cours.Duree, cours.PopulationCible,
                cours.CapaciteMaximale, cours.FormateurNom, cours.FormateurPrenom,
                session.DateDebut, session.ModeDelivrance, 0, cours.CapaciteMaximale));
        }).RequireAuthorization("Formation");

        group.MapPut("{id:guid}", async (Guid id, UpdateSessionRequest req, ISessionRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetByIdWithParticipantsAsync(id, ct);
            if (existing is null) return Results.NotFound();

            existing.CoursId = req.CoursId; existing.DateDebut = req.DateDebut;
            existing.ModeDelivrance = req.ModeDelivrance;

            await repo.UpdateAsync(existing, ct);
            return Results.NoContent();
        }).RequireAuthorization("Formation");

        group.MapDelete("{id:guid}", async (Guid id, ISessionRepository repo, CancellationToken ct) =>
        {
            if (await repo.GetByIdWithParticipantsAsync(id, ct) is null) return Results.NotFound();
            await repo.DeleteAsync(id, ct);
            return Results.NoContent();
        }).RequireAuthorization("Formation");

        return app;
    }

    private static SessionResponse ToResponse(Core.Domain.Entities.Session s) =>
        new(s.Id, s.CoursId, s.Cours.Nom, s.Cours.Duree, s.Cours.PopulationCible, s.Cours.CapaciteMaximale,
            s.Cours.FormateurNom, s.Cours.FormateurPrenom, s.DateDebut, s.ModeDelivrance,
            s.Participants.Count, s.Cours.CapaciteMaximale - s.Participants.Count);
}
