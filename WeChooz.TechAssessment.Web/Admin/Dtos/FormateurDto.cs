using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record FormateurDto
    {
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = null!;
    }
}
