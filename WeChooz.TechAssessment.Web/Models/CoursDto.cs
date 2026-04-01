using WeChooz.TechAssessment.Core.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Models;

public record CoursResponse(
    Guid Id,
    string Nom,
    string Chapo,
    string Description,
    int Duree,
    PopulationCible PopulationCible,
    int CapaciteMaximale,
    string FormateurNom,
    string FormateurPrenom
);

public record CreateCoursRequest(
    string Nom,
    string Chapo,
    string Description,
    int Duree,
    PopulationCible PopulationCible,
    int CapaciteMaximale,
    string FormateurNom,
    string FormateurPrenom
);

public record UpdateCoursRequest(
    string Nom,
    string Chapo,
    string Description,
    int Duree,
    PopulationCible PopulationCible,
    int CapaciteMaximale,
    string FormateurNom,
    string FormateurPrenom
);
