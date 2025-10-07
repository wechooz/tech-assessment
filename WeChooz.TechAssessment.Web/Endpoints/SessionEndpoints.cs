using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Web.Domain.Interfaces;
using WeChooz.TechAssessment.Web.DTOs;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/sessions")
            .WithTags("Sessions")
            .WithOpenApi();

        group.MapGet("/", async (ISessionService sessionService) =>
        {
            var sessions = await sessionService.GetAllSessionsAsync();
            return Results.Ok(sessions.Select(s => s.ToDto()));
        })
        .WithName("GetAllSessions")
        .WithSummary("Get all sessions")
        .Produces<IEnumerable<SessionResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", async (int id, ISessionService sessionService) =>
        {
            var session = await sessionService.GetSessionByIdAsync(id);
            return session is not null ? Results.Ok(session.ToDto()) : Results.NotFound();
        })
        .WithName("GetSessionById")
        .WithSummary("Get session by ID")
        .Produces<SessionResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", async ([FromBody] SessionCreateRequestDto request, ISessionService sessionService) =>
        {
            try
            {
                var session = await sessionService.CreateSessionAsync(request.ToEntity());
                return Results.Created($"/api/sessions/{session.Id}", session.ToDto());
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("CreateSession")
        .WithSummary("Create a new session")
        .Accepts<SessionCreateRequestDto>("application/json")
        .Produces<SessionResponseDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", async (int id, [FromBody] SessionUpdateRequestDto request, ISessionService sessionService) =>
        {
            if (id != request.Id)
                return Results.BadRequest(new { error = "ID mismatch" });

            try
            {
                var updated = await sessionService.UpdateSessionAsync(request.ToEntity());
                return updated ? Results.NoContent() : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("UpdateSession")
        .WithSummary("Update an existing session")
        .Accepts<SessionUpdateRequestDto>("application/json")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", async (int id, ISessionService sessionService) =>
        {
            var deleted = await sessionService.DeleteSessionAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteSession")
        .WithSummary("Delete a session")
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/{id:int}/enroll", async (int id, [FromBody] int participantId, ISessionService sessionService) =>
        {
            try
            {
                var enrolled = await sessionService.EnrollParticipantAsync(id, participantId);
                return enrolled ? Results.Ok(new { message = "Participant enrolled successfully" })
                               : Results.BadRequest(new { error = "Failed to enroll participant" });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("EnrollParticipant")
        .WithSummary("Enroll a participant in a session")
        .Accepts<int>("application/json")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapDelete("/{id:int}/enroll/{participantId:int}", async (int id, int participantId, ISessionService sessionService) =>
        {
            var unenrolled = await sessionService.UnenrollParticipantAsync(id, participantId);
            return unenrolled ? Results.Ok(new { message = "Participant unenrolled successfully" })
                             : Results.BadRequest(new { error = "Failed to unenroll participant" });
        })
        .WithName("UnenrollParticipant")
        .WithSummary("Unenroll a participant from a session")
        .Produces<object>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        group.MapGet("/{id:int}/availability", async (int id, ISessionService sessionService) =>
        {
            var isFull = await sessionService.IsSessionFullAsync(id);
            var availableSpots = await sessionService.GetAvailableSpotsAsync(id);
            return Results.Ok(new { sessionId = id, isFull, availableSpots });
        })
        .WithName("GetSessionAvailability")
        .WithSummary("Get session availability information")
        .Produces<object>(StatusCodes.Status200OK);

        group.MapGet("/upcoming", async (ISessionService sessionService) =>
        {
            var sessions = await sessionService.GetUpcomingSessionsAsync();
            return Results.Ok(sessions.Select(s => s.ToDto()));
        })
        .WithName("GetUpcomingSessions")
        .WithSummary("Get upcoming sessions")
        .Produces<IEnumerable<SessionResponseDto>>(StatusCodes.Status200OK);

        group.MapGet("/by-date-range", async ([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, ISessionService sessionService) =>
        {
            var sessions = await sessionService.GetSessionsByDateRangeAsync(startDate, endDate);
            return Results.Ok(sessions.Select(s => s.ToDto()));
        })
        .WithName("GetSessionsByDateRange")
        .WithSummary("Get sessions within a date range")
        .Produces<IEnumerable<SessionResponseDto>>(StatusCodes.Status200OK);
    }
}
