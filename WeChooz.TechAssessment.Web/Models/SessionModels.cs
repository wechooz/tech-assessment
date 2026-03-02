namespace WeChooz.TechAssessment.Web.Models;

public sealed record SessionAdminDto(
    int Id,
    int CourseId,
    DateTime StartAt,
    int DeliveryMode,
    bool IsCancelled
);

public sealed record SessionCreateDto(
    int CourseId,
    DateTime StartAt,
    int DeliveryMode
);

public sealed record PublicSessionListItemDto(
    int SessionId,
    DateTime StartAt,
    int DeliveryMode,
    int RemainingSeats,

    int CourseId,
    string CourseName,
    string Chapo,
    int TargetPopulation,
    int DurationDays,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName
);

public sealed record PublicSessionDetailDto(
    int SessionId,
    DateTime StartAt,
    int DeliveryMode,
    int RemainingSeats,

    int CourseId,
    string CourseName,
    string Chapo,
    int TargetPopulation,
    int DurationDays,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName,

    string DescriptionHtml
);