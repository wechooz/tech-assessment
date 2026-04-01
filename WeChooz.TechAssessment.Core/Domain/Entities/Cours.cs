using WeChooz.TechAssessment.Core.Domain.Enums;

namespace WeChooz.TechAssessment.Core.Domain.Entities;

public class Cours
{
    public Guid Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Chapo { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Duree { get; set; }
    public PopulationCible PopulationCible { get; set; }
    public int CapaciteMaximale { get; set; }
    public string FormateurNom { get; set; } = string.Empty;
    public string FormateurPrenom { get; set; } = string.Empty;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
