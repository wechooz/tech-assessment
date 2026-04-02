using WeChooz.TechAssessment.Core.Domain.Interfaces;
using WeChooz.TechAssessment.Web.Models;

namespace WeChooz.TechAssessment.Web.Participants;

public static class ParticipantsEndpoints
{
    public static IEndpointRouteBuilder MapParticipantsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("_api/sessions/{sessionId:guid}/participants").RequireAuthorization();

        group.MapGet("", async (Guid sessionId, ISessionRepository sessionRepo, IParticipantRepository repo, CancellationToken ct) =>
        {
            if (await sessionRepo.GetByIdWithParticipantsAsync(sessionId, ct) is null)
                return Results.NotFound("Session introuvable.");
            var items = await repo.GetBySessionIdAsync(sessionId, ct);
            return Results.Ok(items.Select(p => new ParticipantResponse(p.Id, p.SessionId, p.Nom, p.Prenom, p.Email, p.NomEntreprise)));
        });

        group.MapPost("", async (Guid sessionId, AddParticipantRequest req, ISessionRepository sessionRepo, IParticipantRepository repo, CancellationToken ct) =>
        {
            var session = await sessionRepo.GetByIdWithParticipantsAsync(sessionId, ct);
            if (session is null) return Results.NotFound("Session introuvable.");
            if (session.Participants.Count >= session.Cours.CapaciteMaximale) return Results.BadRequest("La session est complète.");
            if (string.IsNullOrWhiteSpace(req.Email)) return Results.BadRequest("L'email est obligatoire.");
            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(req.Email)) return Results.BadRequest("L'email n'est pas valide.");

            var participant = new Core.Domain.Entities.Participant
            {
                SessionId = sessionId, Nom = req.Nom.Trim(), Prenom = req.Prenom.Trim(),
                Email = req.Email.Trim().ToLowerInvariant(), NomEntreprise = req.NomEntreprise.Trim()
            };
            await repo.AddAsync(participant, ct);
            return Results.Created(
                $"/_api/sessions/{sessionId}/participants/{participant.Id}",
                new ParticipantResponse(participant.Id, participant.SessionId, participant.Nom, participant.Prenom, participant.Email, participant.NomEntreprise));
        });

        group.MapPut("{id:guid}", async (Guid sessionId, Guid id, UpdateParticipantRequest req, IParticipantRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetByIdAsync(id, ct);
            if (existing is null || existing.SessionId != sessionId) return Results.NotFound();

            if (!new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(req.Email)) return Results.BadRequest("L'email n'est pas valide.");

            existing.Nom = req.Nom.Trim(); existing.Prenom = req.Prenom.Trim();
            existing.Email = req.Email.Trim().ToLowerInvariant(); existing.NomEntreprise = req.NomEntreprise.Trim();

            await repo.UpdateAsync(existing, ct);
            return Results.NoContent();
        });

        group.MapDelete("{id:guid}", async (Guid sessionId, Guid id, IParticipantRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetByIdAsync(id, ct);
            if (existing is null || existing.SessionId != sessionId) return Results.NotFound();
            await repo.DeleteAsync(id, ct);
            return Results.NoContent();
        });

        return app;
    }
}
