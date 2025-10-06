using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Domain.Entities
{
    public class Participant
    {
        [Key]
        public int Id { get; set; }
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string CompanyName { get; set; } = default!;
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
