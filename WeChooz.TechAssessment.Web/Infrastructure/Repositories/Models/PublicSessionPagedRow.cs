namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record PublicSessionPagedRow(
    int Total,
    int Id,
    string Title,
    string? ShortDescription,
    string Audience,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsLeft,
    string? TrainerName);
