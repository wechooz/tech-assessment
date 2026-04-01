namespace WeChooz.TechAssessment.Core.Domain.Entities;

public class Participant
{
    public Guid Id { get; set; }
    public Guid SessionId { get; set; }
    public Session Session { get; set; } = null!;
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string NomEntreprise { get; set; } = string.Empty;
}
