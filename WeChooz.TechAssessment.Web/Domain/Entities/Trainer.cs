using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Domain.Entities
{
    public class Trainer
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
