namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record PublicSessionRow(
    int Id,
    string Title,
    string? ShortDescription,
    string Audience,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsLeft,
    string? TrainerName);
