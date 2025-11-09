namespace WeChooz.TechAssessment.Web.Public.Dto;

public sealed record SessionListItemDto(
    int Id,
    string Title,
    string? ShortDescription,
    string Audience,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsLeft,
    string? TrainerName
);
