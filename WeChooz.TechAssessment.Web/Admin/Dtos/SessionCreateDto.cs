using System.ComponentModel.DataAnnotations;
using WeChooz.TechAssessment.Data.Entities;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record SessionCreateDto
    {
        public DateTime Date { get; set; }
        [StringLength(10)]
        public string Delivrance { get; set; } = null!;
        public int CoursId { get; set; }
    }
}
