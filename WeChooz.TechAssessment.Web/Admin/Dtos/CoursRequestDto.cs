using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record CoursRequestDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = null!;
        public string Chapo { get; set; } = null!;
        public float Duree { get; set; }
        public string Cible { get; set; } = null!;
        public int Capacite { get; set; }
        public string FormateurFullName { get; set; } = null!;
    }
}
