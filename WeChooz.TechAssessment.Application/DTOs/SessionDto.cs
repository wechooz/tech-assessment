namespace WeChooz.TechAssessment.Application.DTOs;
public class SessionDto
{
    public Guid Id { get; set; }
    public Guid CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public string DeliveryMode { get; set; } = string.Empty;
    public int ParticipantCount { get; set; }
    public int RemainingCapacity { get; set; }

    public string CourseShortDescription { get; set; } = string.Empty;
    public string CourseLongDescription { get; set; } = string.Empty;
    public string CourseTargetAudience { get; set; } = string.Empty;
    public int CourseDurationInDays { get; set; }
    public string CourseTrainerFirstName { get; set; } = string.Empty;
    public string CourseTrainerLastName { get; set; } = string.Empty;
}