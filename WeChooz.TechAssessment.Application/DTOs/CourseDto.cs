using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.DTOs
{
    public class CourseDto
    {
        public CourseDto()
        {

        }

        public CourseDto(
            int id, string name, string shortDescription, string longDescription, int durationDays,
            TargetAudience targetPopulation, int maxCapacity, string trainerFullName)
        {
            Id = id;
            Name = name;
            ShortDescription = shortDescription;
            LongDescription = longDescription;
            DurationDays = durationDays;
            TargetPopulation = targetPopulation;
            MaxCapacity = maxCapacity;
            TrainerFullName = trainerFullName;
        }

        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ShortDescription { get; set; } = null!;
        public string LongDescription { get; set; } = null!;
        public int DurationDays { get; set; }
        public TargetAudience TargetPopulation { get; set; }
        public int MaxCapacity { get; set; }
        public string TrainerFullName { get; set; } = null!;
    }
}
