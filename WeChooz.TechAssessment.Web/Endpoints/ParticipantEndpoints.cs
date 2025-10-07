using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class ParticipantEndpoints
{
    public static void MapParticipantEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/participants")
            .WithTags("Participants")
            .WithOpenApi();

        group.MapGet("/", async (IParticipantService participantService) =>
        {
            var participants = await participantService.GetAllParticipantsAsync();
            return Results.Ok(participants.Select(p => p.ToDto()));
        })
        .WithName("GetAllParticipants")
        .WithSummary("Get all participants")
        .Produces<IEnumerable<ParticipantResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (int id, IParticipantService participantService) =>
        {
            var participant = await participantService.GetParticipantByIdAsync(id);
            return participant is not null ? Results.Ok(participant.ToDto()) : Results.NotFound();
        })
        .WithName("GetParticipantById")
        .WithSummary("Get participant by ID")
        .Produces<ParticipantResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async ([FromBody] ParticipantCreateRequestDto request, IParticipantService participantService) =>
        {
            try
            {
                var participant = await participantService.CreateParticipantAsync(request.ToEntity());
                return Results.Created($"/api/participants/{participant.Id}", participant.ToDto());
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("CreateParticipant")
        .WithSummary("Create a new participant")
        .Accepts<ParticipantCreateRequestDto>("application/json")
        .Produces<ParticipantResponseDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", async (int id, [FromBody] ParticipantUpdateRequestDto request, IParticipantService participantService) =>
        {
            if (id != request.Id)
                return Results.BadRequest(new { error = "ID mismatch" });

            try
            {
                var updated = await participantService.UpdateParticipantAsync(request.ToEntity());
                return updated ? Results.NoContent() : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("UpdateParticipant")
        .WithSummary("Update an existing participant")
        .Accepts<ParticipantUpdateRequestDto>("application/json")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", async (int id, IParticipantService participantService) =>
        {
            var deleted = await participantService.DeleteParticipantAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteParticipant")
        .WithSummary("Delete a participant")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/search", async ([FromQuery] string? q, IParticipantService participantService) =>
        {
            var participants = await participantService.SearchParticipantsAsync(q ?? "");
            return Results.Ok(participants.Select(p => p.ToDto()));
        })
        .WithName("SearchParticipants")
        .WithSummary("Search participants by name or email")
        .Produces<IEnumerable<ParticipantResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/by-company", async ([FromQuery] string company, IParticipantService participantService) =>
        {
            if (string.IsNullOrWhiteSpace(company))
                return Results.BadRequest(new { error = "Company name is required" });

            var participants = await participantService.GetParticipantsByCompanyAsync(company);
            return Results.Ok(participants.Select(p => p.ToDto()));
        })
        .WithName("GetParticipantsByCompany")
        .WithSummary("Get participants by company name")
        .Produces<IEnumerable<ParticipantResponseDto>>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}/sessions", async (int id, IParticipantService participantService) =>
        {
            var sessions = await participantService.GetParticipantSessionsAsync(id);
            return Results.Ok(sessions.Select(s => s.ToDto()));
        })
        .WithName("GetParticipantSessions")
        .WithSummary("Get all sessions for a participant")
        .Produces<IEnumerable<SessionResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/email-availability", async ([FromQuery] string email, [FromQuery] int? excludeId, IParticipantService participantService) =>
        {
            if (string.IsNullOrWhiteSpace(email))
                return Results.BadRequest(new { error = "Email is required" });

            var isAvailable = await participantService.IsEmailAvailableAsync(email, excludeId);
            return Results.Ok(new { email, isAvailable });
        })
        .WithName("CheckEmailAvailability")
        .WithSummary("Check if email is available for registration")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);
    }
}
