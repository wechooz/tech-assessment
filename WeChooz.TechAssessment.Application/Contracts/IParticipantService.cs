using WeChooz.TechAssessment.Application.DTOs;

namespace WeChooz.TechAssessment.Application.Contracts
{
    /// <summary>
    /// Defines service-level operations on participants
    /// </summary>
    public interface IParticipantService
    {
        public Task<IEnumerable<ParticipantDto>> GetBySessionAsync(int sessionId);

        public Task<ParticipantDto> AddAsync(ParticipantDto dto);

        public Task DeleteAsync(int id);
    }
}
