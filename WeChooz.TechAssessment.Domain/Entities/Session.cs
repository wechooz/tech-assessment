using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Domain.Entities
{
    public class Session : DomainEntity
    {
        public Session()
        {

        }

        public Session(
            int id, int courseId, Course course, DateTime startDate, DeliveryMode mode, ICollection<Participant> participants) : base(id)
        {
            CourseId = courseId;
            Course = course;
            StartDate = startDate;
            Mode = mode;
            Participants = participants;
        }

        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DeliveryMode Mode { get; set; }

        public ICollection<Participant> Participants { get; set; } = [];
    }
}
