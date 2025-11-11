namespace WeChooz.TechAssessment.Web.Public.Dto;

public sealed record SessionDetailDto(
    int Id,
    int CourseId,
    string Title,
    string? ShortDescription,
    string? LongDescriptionMarkdown,
    string? LongDescriptionHtml,
    string Audience,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsTotal,
    int SeatsTaken,
    int SeatsLeft,
    int? TrainerId,
    string? TrainerFirstName,
    string? TrainerLastName,
    string? TrainerEmail
);
