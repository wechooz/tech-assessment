using System.ComponentModel.DataAnnotations;
using WeChooz.TechAssessment.Web.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Domain.Entities
{
    public class Session
    {
        [Key]
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public SessionMode Mode { get; set; } = default!;
        public ICollection<Participant> Participants { get; set; } = new List<Participant>();
    }
}
