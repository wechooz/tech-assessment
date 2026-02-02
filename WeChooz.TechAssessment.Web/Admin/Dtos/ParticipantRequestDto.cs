using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record ParticipantRequestDto
    {
        public int ParticipantId { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Entreprise { get; set; } = null!;
        public List<SessionParticipantDto> Sessions { get; set; }

    }
}
