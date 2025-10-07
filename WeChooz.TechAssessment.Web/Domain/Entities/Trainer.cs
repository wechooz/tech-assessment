namespace WeChooz.TechAssessment.Web.Domain.Entities
{
    public class Trainer : BaseEntity
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
