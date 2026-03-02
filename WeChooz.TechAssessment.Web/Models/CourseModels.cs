namespace WeChooz.TechAssessment.Web.Models;

public sealed record CourseDto(
    int Id,
    string Name,
    string Chapo,
    string DescriptionMarkdown,
    int DurationDays,
    int TargetPopulation,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName
);

public sealed record CourseCreateDto(
    string Name,
    string Chapo,
    string DescriptionMarkdown,
    int DurationDays,
    int TargetPopulation,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName
);