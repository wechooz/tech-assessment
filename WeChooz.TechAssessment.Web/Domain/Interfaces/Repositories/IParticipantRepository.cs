using WeChooz.TechAssessment.Web.Domain.Entities;

namespace WeChooz.TechAssessment.Web.Domain.Interfaces
{
    public interface IParticipantRepository : IRepository<Participant>
    {
        Task<Participant?> GetByEmailAsync(string email);
        Task<Participant?> GetWithSessionsAsync(int id);
        Task<IEnumerable<Participant>> GetBySessionIdAsync(int sessionId);
        Task<bool> EmailExistsAsync(string email);
    }
}
