using System.ComponentModel.DataAnnotations;
using WeChooz.TechAssessment.Data.Entities;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record FormateurRequestDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;
        public List<string> Cours { get; set; } = new();
    }
}
