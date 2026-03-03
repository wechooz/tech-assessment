using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Models;

public record CreateCourseInput(
    string Name,
    string ShortDescription,
    string LongDescription,
    int DurationInDays,
    TargetAudience TargetAudience,
    int MaxCapacity,
    string TrainerFirstName,
    string TrainerLastName);
