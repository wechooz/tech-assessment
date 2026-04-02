using WeChooz.TechAssessment.Core.Domain.Enums;

namespace WeChooz.TechAssessment.Web.Models;

public record SessionResponse(
    Guid Id,
    Guid CoursId,
    string CoursNom,
    int CoursDuree,
    PopulationCible CoursPopulationCible,
    int CoursCapaciteMaximale,
    string CoursFormateurNom,
    string CoursFormateurPrenom,
    DateTime DateDebut,
    ModeDelivrance ModeDelivrance,
    int NombreParticipants,
    int PlacesRestantes
);

public record PublicSessionResponse(
    Guid Id,
    Guid CoursId,
    string CoursNom,
    string CoursChapo,
    string CoursDescription,
    int CoursDuree,
    PopulationCible CoursPopulationCible,
    int CoursCapaciteMaximale,
    string CoursFormateurNom,
    string CoursFormateurPrenom,
    DateTime DateDebut,
    ModeDelivrance ModeDelivrance,
    int NombreParticipants,
    int PlacesRestantes
);

public record CreateSessionRequest(
    Guid CoursId,
    DateTime DateDebut,
    ModeDelivrance ModeDelivrance
);

public record UpdateSessionRequest(
    Guid CoursId,
    DateTime DateDebut,
    ModeDelivrance ModeDelivrance
);
