namespace WeChooz.TechAssessment.Web.Admin.Dtos
{
    public record SessionRequestDto
    {
        public int SessionId { get; set; }
        public DateTime Date { get; set; }
        public string Delivrance { get; set; } = null!;
        public int CoursId { get; set; }
        public IEnumerable<string> Participants { get; set; } = [];
    }
}
