namespace WeChooz.TechAssessment.Web.Home.Dtos
{
    public record SessionDetailsDto
    {
        public int SessionId { get; set; }
        public int CoursId { get; set; }
        public string CoursName { get; set; } = null!;
        public string Chapo { get; set; } = null!;
        public string? Description { get; set; }
        public string Cible { get; set; } = null!;
        public DateTime DateSession { get; set; }
        public float DureeCours { get; set; }
        public string Delivrance { get; set; } = null!;
        public int NbPlacesRestantes { get; set; }
        public string Formateur { get; set; } = null!;
    }
}
