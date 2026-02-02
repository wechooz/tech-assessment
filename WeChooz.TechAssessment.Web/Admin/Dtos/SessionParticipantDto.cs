namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record SessionParticipantDto
    {
        public DateTime Date { get; set; }
        public string CoursName { get; set; } = null!;
        public string Cible { get; set; } = null!;
    }
}
