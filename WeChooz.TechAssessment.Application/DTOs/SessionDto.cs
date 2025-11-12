using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.DTOs
{
    public class SessionDto
    {
        public SessionDto()
        {

        }

        public SessionDto(
            int id, int courseId, DateTime startDate, DeliveryMode mode)
        {
            Id = id;
            CourseId = courseId;
            StartDate = startDate;
            Mode = mode;
        }

        public int Id { get; set; }
        public int CourseId { get; set; }
        public DateTime StartDate { get; set; }
        public DeliveryMode Mode { get; set; }
        public string CourseName { get; set; } = null!;
        public int RemainingSeats { get; set; }
    }
}
