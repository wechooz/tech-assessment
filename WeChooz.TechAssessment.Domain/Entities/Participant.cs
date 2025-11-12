namespace WeChooz.TechAssessment.Domain.Entities
{
    public class Participant : DomainEntity
    {
        public Participant()
        {

        }

        public Participant(
            int id, int sessionId, string firstName, string lastName, string email, 
            string companyName, Session session) : base(id)
        {
            SessionId = sessionId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            CompanyName = companyName;
            Session = session;
        }

        public int SessionId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string CompanyName { get; set; } = null!;

        public Session Session { get; set; } = null!;
    }
}
