using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record ParticipantCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [StringLength(100)]
        public string Entreprise { get; set; } = null!;
    }
}
