namespace WeChooz.TechAssessment.Web.Models;

public record ParticipantResponse(
    Guid Id,
    Guid SessionId,
    string Nom,
    string Prenom,
    string Email,
    string NomEntreprise
);

public record AddParticipantRequest(
    string Nom,
    string Prenom,
    string Email,
    string NomEntreprise
);

public record UpdateParticipantRequest(
    string Nom,
    string Prenom,
    string Email,
    string NomEntreprise
);
