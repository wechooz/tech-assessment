using System.ComponentModel.DataAnnotations;

namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record CoursCreateDto
    {
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        [StringLength(250)]
        public string Chapo { get; set; } = null!;
        [StringLength(2500)]
        public string Description { get; set; } = null!;
        public float Duree { get; set; }
        [StringLength(25)]
        public string Cible { get; set; } = null!;
        public int Capacite { get; set; }
        public int FormateurId { get; set; }
    }
}
