namespace WeChooz.TechAssessment.Application.DTOs;
public class CourseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string LongDescription { get; set; } = string.Empty;
    public int DurationInDays { get; set; }
    public string TargetAudience { get; set; } = string.Empty;
    public int MaxCapacity { get; set; }
    public string TrainerFirstName { get; set; } = string.Empty;
    public string TrainerLastName { get; set; } = string.Empty;
}
