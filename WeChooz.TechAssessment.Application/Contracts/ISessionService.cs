using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Enums;

namespace WeChooz.TechAssessment.Application.Contracts
{
    /// <summary>
    /// Defines service-level operations on sessions
    /// </summary>
    public interface ISessionService
    {
        /// <summary>
        /// Get all sessions verifying the given filters
        /// </summary>
        /// <param name="population"></param>
        /// <param name="mode"></param>
        /// <param name="startDateMin"></param>
        /// <param name="startDateMax"></param>
        /// <returns></returns>
        public Task<IEnumerable<SessionDto>> GetAllAsync(
            TargetAudience? population = null,
            DeliveryMode? mode = null,
            DateTime? startDateMin = null,
            DateTime? startDateMax = null);

        /// <summary>
        /// Get a single session by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<SessionDto?> GetByIdAsync(int id);

        /// <summary>
        /// Save a new session
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Task<SessionDto> CreateAsync(SessionDto dto);

        /// <summary>
        /// Update an existing session
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        public Task UpdateAsync(SessionDto dto);

        /// <summary>
        /// Remove a session
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task DeleteAsync(int id);
    }
}
