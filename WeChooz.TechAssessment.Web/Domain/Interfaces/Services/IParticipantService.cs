using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces;

public interface IParticipantService
{
    Task<IEnumerable<Participant>> GetAllParticipantsAsync();
    Task<Participant?> GetParticipantByIdAsync(int id);
    Task<Participant> CreateParticipantAsync(Participant participant);
    Task<bool> UpdateParticipantAsync(Participant participant);
    Task<bool> DeleteParticipantAsync(int id);
    Task<bool> IsEmailAvailableAsync(string email, int? excludeParticipantId = null);
    Task<IEnumerable<Participant>> SearchParticipantsAsync(string searchTerm);
    Task<IEnumerable<Participant>> GetParticipantsByCompanyAsync(string companyName);
    Task<IEnumerable<Session>> GetParticipantSessionsAsync(int participantId);
}
