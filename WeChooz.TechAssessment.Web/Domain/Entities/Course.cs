using System.ComponentModel.DataAnnotations;
using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Domain.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string ShortDescription { get; set; } = default!;
        public string LongDescriptionMarkdown { get; set; } = default!;
        public int DurationDays { get; set; }
        public Audience TargetAudience { get; set; }
        public int MaxCapacity { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer{ get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
