namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record SessionDetailRequestDto
    {
        public int SessionId { get; set; }
        public DateTime Date { get; set; }
        public string Delivrance { get; set; } = null!;
        public string CoursName { get; set; } = null!;
        public string Chapo { get; set; } = null!;
        public string Cible { get; set; } = null!;
        public int Capacite { get; set; }
        public string Formateur { get; set; } = null!;
        public IEnumerable<string> Participants { get; set; } = [];
    }
}
