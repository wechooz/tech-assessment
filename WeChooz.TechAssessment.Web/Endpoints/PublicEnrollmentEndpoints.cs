using System;
using System.Text.RegularExpressions;
using Microsoft.Net.Http.Headers;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;
using WeChooz.TechAssessment.Web.Infrastructure.Errors;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories;
using WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;
using WeChooz.TechAssessment.Web.Infrastructure.Validation;

namespace WeChooz.TechAssessment.Web.Endpoints;

public static class PublicEnrollmentEndpoints
{
    public static IEndpointRouteBuilder MapPublicEnrollmentEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost($"{RoutePrefixes.Public}/sessions/{{id:int}}/enroll", async (
                IEnrollmentRepository enrollmentRepository,
                HttpContext httpContext,
                int id,
                EnrollmentRequest request,
                CancellationToken ct) =>
            {
                if (request is null)
                {
                    return ErrorMapper.Problem(DomainErrors.Validation("Requête invalide."));
                }

                var firstNameRaw = request.FirstName?.Trim();
                if (string.IsNullOrWhiteSpace(firstNameRaw))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation("Veuillez renseigner un prénom."));
                }
                var firstName = NormalizePersonField(firstNameRaw, 100);

                var lastNameRaw = request.LastName?.Trim();
                if (string.IsNullOrWhiteSpace(lastNameRaw))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation("Veuillez renseigner un nom."));
                }
                var lastName = NormalizePersonField(lastNameRaw, 100);

                if (!EmailValidator.TryNormalize(request.Email, out var email, out var emailError))
                {
                    return ErrorMapper.Problem(DomainErrors.Validation(emailError!));
                }

                var companyName = NormalizeCompanyName(request.CompanyName);

                var operation = await enrollmentRepository.EnrollAsync(id, new EnrollmentRequestData(firstName, lastName, email, companyName), ct);
                return operation.Status switch
                {
                    EnrollmentStatus.SessionNotFound => ErrorMapper.Problem(DomainErrors.NotFound("Session introuvable.")),
                    EnrollmentStatus.NoSeatsAvailable => ErrorMapper.Problem(DomainErrors.CapacityExceeded("Il n'y a plus de places disponibles pour cette session.")),
                    EnrollmentStatus.AlreadyEnrolled => ErrorMapper.Problem(DomainErrors.DuplicateEmailInSession("Ce participant est déjà inscrit à cette session.")),
                    EnrollmentStatus.Success => BuildEnrollmentResponse(httpContext, id, operation, alreadyEnrolled: false),
                    _ => ErrorMapper.Problem(DomainErrors.Validation("Impossible de traiter l'inscription."))
                };
            })
            .WithName("Public_EnrollInSession")
            .WithOpenApi();

        return app;
    }

    private static IResult BuildEnrollmentResponse(HttpContext context, int sessionId, EnrollmentOperationResult operation, bool alreadyEnrolled)
    {
        var redirectUrl = BuildRedirectUrl(sessionId, alreadyEnrolled, operation.SeatsLeft);
        if (PrefersHtmlRedirect(context))
        {
            return Results.Redirect(redirectUrl);
        }

        var response = new EnrollmentResponse(sessionId, operation.ParticipantId, alreadyEnrolled, operation.SeatsLeft, redirectUrl);
        return Results.Ok(response);
    }

    private static string NormalizePersonField(string value, int maxLength)
    {
        var normalized = Regex.Replace(value, @"\s+", " ").Trim();
        if (normalized.Length > maxLength)
        {
            normalized = normalized[..maxLength];
        }
        return normalized;
    }

    private static string? NormalizeCompanyName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var sanitized = Regex.Replace(value, @"\s+", " ").Trim();
        if (sanitized.Length > 200)
        {
            sanitized = sanitized[..200];
        }

        return sanitized;
    }

    private static bool PrefersHtmlRedirect(HttpContext context)
    {
        if (!context.Request.Headers.TryGetValue(HeaderNames.Accept, out var accept))
        {
            return false;
        }

        foreach (var value in accept)
        {
            if (value?.IndexOf("text/html", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    private static string BuildRedirectUrl(int sessionId, bool alreadyEnrolled, int seatsLeft)
    {
        var status = alreadyEnrolled ? "already" : "success";
        var query = $"sessionId={sessionId}&status={status}&seatsLeft={Math.Max(0, seatsLeft)}";
        return $"/inscription/success?{query}";
    }
}

file sealed record EnrollmentRequest(string FirstName, string LastName, string Email, string? CompanyName);

file sealed record EnrollmentResponse(int SessionId, int ParticipantId, bool AlreadyEnrolled, int SeatsLeft, string RedirectUrl);
