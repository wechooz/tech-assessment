namespace WeChooz.TechAssessment.Application.DTOs
{
    public class ParticipantDto
    {
        public ParticipantDto()
        {

        }

        public ParticipantDto(
            int id, int sessionId, string firstName, string lastName, string email, string companyName)
        {
            Id = id;
            SessionId = sessionId;
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            CompanyName = companyName;
        }

        public int Id { get; set; }
        public int SessionId { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string CompanyName { get; set; } = null!;
    }
}
