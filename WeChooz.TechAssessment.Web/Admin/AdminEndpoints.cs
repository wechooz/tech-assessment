using System.Security.Claims;
using Microsoft.AspNetCore.Builder;
using WeChooz.TechAssessment.Web.Admin.Dto;
using WeChooz.TechAssessment.Web.Features.Admin.Auth;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Errors;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Web.Admin;

internal static class AdminEndpoints
{
    public static IEndpointRouteBuilder MapAdminEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var admin = endpoints.MapGroup(RoutePrefixes.Admin).RequireAuthorization();
        admin.MapLogoutEndpoint();

        admin.MapGet("/me", (ClaimsPrincipal principal) =>
        {
            var login = principal.Identity?.Name ?? "inconnu";
            var isFormation = principal.IsInRole(Roles.Formation);
            var isSales = principal.IsInRole(Roles.Sales);

            return Results.Ok(new AdminProfileDto(
                login,
                isFormation,
                isFormation,
                isFormation,
                isFormation || isSales));
        });

        MapCourseEndpoints(admin);
        MapTrainerEndpoints(admin);
        MapSessionEndpoints(admin);
        MapParticipantEndpoints(admin);

        return endpoints;
    }

    private static void MapCourseEndpoints(RouteGroupBuilder admin)
    {
        admin.MapGet("/courses", async (ICourseRepository courseRepository, CancellationToken ct) =>
            {
                var items = await courseRepository.ListAsync(ct);
                return Results.Ok(items);
            })
            .RequireAuthorization("Formation");

        admin.MapGet("/courses/{id:int}", async (ICourseRepository courseRepository, int id, CancellationToken ct) =>
            {
                var course = await courseRepository.GetDetailAsync(id, ct);
                return course is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Cours introuvable."))
                    : Results.Ok(course);
            })
            .RequireAuthorization("Formation");

        admin.MapPost("/courses", async (ICourseRepository courseRepository, ITrainerRepository trainerRepository, CourseCreateDto dto, CancellationToken ct) =>
            {
                if (!Guards.TryNotNullOrWhiteSpace(dto.Title, "Veuillez renseigner un titre.", out var title, out var error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryNormalizeAudience(dto.Audience, out var normalizedAudience, out error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryNormalizeMode(dto.DeliveryMode, out var normalizedMode, out error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.DurationDays is int durationDays && !Guards.TryGreaterThan(durationDays, 0, "Veuillez indiquer une durée en jours strictement positive.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.MaxCapacity is int maxCapacity && !Guards.TryNonNegative(maxCapacity, "Veuillez renseigner une capacité maximale supérieure ou égale à 0.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.DefaultTrainerId is int defaultTrainerId && !await trainerRepository.ExistsAsync(defaultTrainerId, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le formateur par défaut spécifié n'existe pas."));
                }

                var (markdown, html) = CourseContentFormatter.Normalize(dto.LongDescriptionMarkdown, dto.LongDescriptionHtml);
                var created = await courseRepository.CreateAsync(new CourseWriteModel(
                    title,
                    dto.ShortDescription,
                    markdown,
                    html,
                    normalizedAudience!,
                    normalizedMode!,
                    dto.DurationDays,
                    dto.MaxCapacity,
                    dto.DefaultTrainerId), ct);

                return Results.Created($"{RoutePrefixes.Admin}/courses/{created.Id}", created);
            })
            .RequireAuthorization("Formation");

        admin.MapPut("/courses/{id:int}", async (ICourseRepository courseRepository, ITrainerRepository trainerRepository, int id, CourseUpdateDto dto, CancellationToken ct) =>
            {
                if (!Guards.TryNotNullOrWhiteSpace(dto.Title, "Veuillez renseigner un titre.", out var title, out var error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryNormalizeAudience(dto.Audience, out var normalizedAudience, out error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!FilterValidator.TryNormalizeMode(dto.DeliveryMode, out var normalizedMode, out error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.DurationDays is int durationDays && !Guards.TryGreaterThan(durationDays, 0, "Veuillez indiquer une durée en jours strictement positive.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.MaxCapacity is int maxCapacity && !Guards.TryNonNegative(maxCapacity, "Veuillez renseigner une capacité maximale supérieure ou égale à 0.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (dto.DefaultTrainerId is int defaultTrainerId && !await trainerRepository.ExistsAsync(defaultTrainerId, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le formateur par défaut spécifié n'existe pas."));
                }

                var (markdown, html) = CourseContentFormatter.Normalize(dto.LongDescriptionMarkdown, dto.LongDescriptionHtml);
                var updated = await courseRepository.UpdateAsync(id, new CourseWriteModel(
                    title,
                    dto.ShortDescription,
                    markdown,
                    html,
                    normalizedAudience!,
                    normalizedMode!,
                    dto.DurationDays,
                    dto.MaxCapacity,
                    dto.DefaultTrainerId), ct);

                return updated is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Cours introuvable."))
                    : Results.Ok(updated);
            })
            .RequireAuthorization("Formation");

        admin.MapDelete("/courses/{id:int}", async (ICourseRepository courseRepository, int id, CancellationToken ct) =>
            {
                if (await courseRepository.HasSessionsAsync(id, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.Conflict("Impossible de supprimer ce cours car des sessions y sont rattachées."));
                }

                var deleted = await courseRepository.DeleteAsync(id, ct);
                return deleted
                    ? Results.NoContent()
                    : ErrorMapper.Problem(DomainErrors.NotFound("Cours introuvable."));
            })
            .RequireAuthorization("Formation");
    }

    private static void MapTrainerEndpoints(RouteGroupBuilder admin)
    {
        admin.MapGet("/trainers", async (ITrainerRepository trainerRepository, CancellationToken ct) =>
            {
                var items = await trainerRepository.ListAsync(ct);
                return Results.Ok(items);
            })
            .RequireAuthorization("Formation");

        admin.MapGet("/trainers/{id:int}", async (ITrainerRepository trainerRepository, int id, CancellationToken ct) =>
            {
                var trainer = await trainerRepository.GetDetailAsync(id, ct);
                return trainer is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Formateur introuvable."))
                    : Results.Ok(trainer);
            })
            .RequireAuthorization("Formation");

        admin.MapPost("/trainers", async (ITrainerRepository trainerRepository, TrainerCreateDto dto, CancellationToken ct) =>
            {
                if (!Guards.TryNotNullOrWhiteSpace(dto.FirstName, "Veuillez renseigner un prénom.", out var firstName, out var error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!Guards.TryNotNullOrWhiteSpace(dto.LastName, "Veuillez renseigner un nom.", out var lastName, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!EmailValidator.TryNormalize(dto.Email, out var normalizedEmail, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (await trainerRepository.EmailExistsAsync(normalizedEmail, null, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.DuplicateEmailInSession("Un formateur avec cet e-mail existe déjà."));
                }

                var created = await trainerRepository.CreateAsync(new TrainerWriteModel(firstName, lastName, normalizedEmail), ct);
                return Results.Created($"{RoutePrefixes.Admin}/trainers/{created.Id}", created);
            })
            .RequireAuthorization("Formation");

        admin.MapPut("/trainers/{id:int}", async (ITrainerRepository trainerRepository, int id, TrainerUpdateDto dto, CancellationToken ct) =>
            {
                if (!Guards.TryNotNullOrWhiteSpace(dto.FirstName, "Veuillez renseigner un prénom.", out var firstName, out var error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!Guards.TryNotNullOrWhiteSpace(dto.LastName, "Veuillez renseigner un nom.", out var lastName, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!EmailValidator.TryNormalize(dto.Email, out var normalizedEmail, out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (await trainerRepository.EmailExistsAsync(normalizedEmail, id, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.DuplicateEmailInSession("Un formateur avec cet e-mail existe déjà."));
                }

                var updated = await trainerRepository.UpdateAsync(id, new TrainerWriteModel(firstName, lastName, normalizedEmail), ct);
                return updated is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Formateur introuvable."))
                    : Results.Ok(updated);
            })
            .RequireAuthorization("Formation");

        admin.MapDelete("/trainers/{id:int}", async (ITrainerRepository trainerRepository, int id, CancellationToken ct) =>
            {
                if (await trainerRepository.IsInUseAsync(id, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.Conflict("Impossible de supprimer ce formateur car il est utilisé par au moins une session."));
                }

                var deleted = await trainerRepository.DeleteAsync(id, ct);
                return deleted
                    ? Results.NoContent()
                    : ErrorMapper.Problem(DomainErrors.NotFound("Formateur introuvable."));
            })
            .RequireAuthorization("Formation");
    }

    private static void MapSessionEndpoints(RouteGroupBuilder admin)
    {
        admin.MapGet("/sessions", async (ISessionRepository sessionRepository, CancellationToken ct) =>
            {
                var items = await sessionRepository.ListAdminSessionsAsync(ct);
                return Results.Ok(items);
            })
            .RequireAuthorization("Formation");

        admin.MapGet("/sessions/{id:int}", async (ISessionRepository sessionRepository, int id, CancellationToken ct) =>
            {
                var session = await sessionRepository.GetAdminSessionDetailAsync(id, ct);
                return session is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Session introuvable."))
                    : Results.Ok(session);
            })
            .RequireAuthorization("Formation");

        admin.MapPost("/sessions", async (ISessionRepository sessionRepository, ICourseRepository courseRepository, ITrainerRepository trainerRepository, SessionCreateDto dto, CancellationToken ct) =>
            {
                if (!FilterValidator.TryNormalizeMode(dto.DeliveryMode, out var normalizedMode, out var error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                var course = await courseRepository.GetDetailAsync(dto.CourseId, ct);
                if (course is null)
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le cours spécifié n'existe pas."));
                }

                var durationFromCourse = course.DurationDays.HasValue
                    ? course.DurationDays.Value * TrainingDefaults.HoursPerDay
                    : (int?)null;
                var durationHours = dto.DurationHours ?? durationFromCourse ?? TrainingDefaults.DefaultSessionDurationHours;
                if (!Guards.TryGreaterThan(durationHours, 0, "Veuillez indiquer une durée strictement positive.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                var seatsTotal = dto.SeatsTotal ?? course.MaxCapacity;
                if (seatsTotal is null)
                {
                    return ErrorMapper.Problem(DomainErrors.Validation("Veuillez indiquer un nombre de places totales ou définir une capacité sur le cours."));
                }

                if (!Guards.TryNonNegative(seatsTotal.Value, "Veuillez indiquer un nombre de places totales supérieur ou égal à 0.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                var trainerId = dto.TrainerId ?? course.DefaultTrainerId;
                if (trainerId is int resolvedTrainerId && !await trainerRepository.ExistsAsync(resolvedTrainerId, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le formateur spécifié n'existe pas."));
                }

                var model = new SessionWriteModel(
                    dto.CourseId,
                    trainerId,
                    dto.StartDate,
                    durationHours,
                    normalizedMode!,
                    seatsTotal.Value,
                    0);

                var created = await sessionRepository.CreateAdminSessionAsync(model, ct);
                return Results.Created($"{RoutePrefixes.Admin}/sessions/{created.Id}", created);
            })
            .RequireAuthorization("Formation");

        admin.MapPut("/sessions/{id:int}", async (ISessionRepository sessionRepository, ICourseRepository courseRepository, ITrainerRepository trainerRepository, int id, SessionUpdateDto dto, CancellationToken ct) =>
            {
                if (!FilterValidator.TryNormalizeMode(dto.DeliveryMode, out var normalizedMode, out var error, required: true))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!Guards.TryGreaterThan(dto.DurationHours, 0, "Veuillez indiquer une durée strictement positive.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!Guards.TryNonNegative(dto.SeatsTotal, "Veuillez indiquer un nombre de places totales supérieur ou égal à 0.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!Guards.TryWithinRange(dto.SeatsTaken, 0, dto.SeatsTotal, "Veuillez indiquer un nombre de places réservées compris entre 0 et le total.", out error))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(error!));
                }

                if (!await courseRepository.ExistsAsync(dto.CourseId, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le cours spécifié n'existe pas."));
                }

                if (dto.TrainerId is int trainerId && !await trainerRepository.ExistsAsync(trainerId, ct))
                {
                    return ErrorMapper.Problem(DomainErrors.NotFound("Le formateur spécifié n'existe pas."));
                }

                var model = new SessionWriteModel(
                    dto.CourseId,
                    dto.TrainerId,
                    dto.StartDate,
                    dto.DurationHours,
                    normalizedMode!,
                    dto.SeatsTotal,
                    dto.SeatsTaken);

                var updated = await sessionRepository.UpdateAdminSessionAsync(id, model, ct);
                return updated is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Session introuvable."))
                    : Results.Ok(updated);
            })
            .RequireAuthorization("Formation");

        admin.MapDelete("/sessions/{id:int}", async (ISessionRepository sessionRepository, int id, CancellationToken ct) =>
            {
                var deleted = await sessionRepository.DeleteAdminSessionAsync(id, ct);
                return deleted
                    ? Results.NoContent()
                    : ErrorMapper.Problem(DomainErrors.NotFound("Session introuvable."));
            })
            .RequireAuthorization("Formation");
    }

    private static void MapParticipantEndpoints(RouteGroupBuilder admin)
    {
        admin.MapGet("/participants", async (IParticipantAdminService participantService, CancellationToken ct) =>
            {
                var participants = await participantService.ListAsync(ct);
                return Results.Ok(participants);
            })
            .RequireAuthorization("Participants");

        admin.MapGet("/participants/{id:int}", async (IParticipantAdminService participantService, int id, CancellationToken ct) =>
            {
                var detail = await participantService.GetDetailAsync(id, ct);
                return detail is null
                    ? ErrorMapper.Problem(DomainErrors.NotFound("Participant introuvable."))
                    : Results.Ok(detail);
            })
            .RequireAuthorization("Participants");

        admin.MapPut("/participants/{id:int}/note", async (IParticipantAdminService participantService, int id, ParticipantNoteUpdateDto dto, CancellationToken ct) =>
            {
                var normalized = NormalizeAdminNote(dto?.Note);
                var updated = await participantService.UpdateNoteAsync(id, normalized, ct);
                return updated
                    ? Results.NoContent()
                    : ErrorMapper.Problem(DomainErrors.NotFound("Participant introuvable."));
            })
            .RequireAuthorization("Participants");
    }

    private static string? NormalizeAdminNote(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length > 1024 ? trimmed[..1024] : trimmed;
    }
}
