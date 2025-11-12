using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Query
{
    public interface IParticipantQueryRepository : IQueryRepository<Participant> { }

    /// <summary>
    /// Defines <see cref="Participant"/> Read operations
    /// </summary>
    public class ParticipantQueryRepository : QueryRepository<Participant>, IParticipantQueryRepository
    {
        public ParticipantQueryRepository(TrainingContext context, ILogger<QueryRepository<Participant>> logger) : base(context, logger)
        {
            
        }

        /// <summary>
        /// Returns all Participants verifying the supplied predicate and optionally includes related entities.
        /// </summary>
        /// <param name="predicate">The search predicate expression.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<IEnumerable<Participant>> GetAllAsync(Expression<Func<Participant, bool>>? predicate = null, params Expression<Func<Participant, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Participants from database...");
                var result = await base.GetAllAsync(predicate, includes);
                _logger.LogInformation($"successfully retrieved {result.Count()} participants");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve participants from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Returns the Participant having the supplied Id if it exists and optionally includes related entities.
        /// </summary>
        /// <param name="id">Target entity ID.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<Participant?> GetByIdAsync(int id, params Expression<Func<Participant, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Participant with Id {id} from database...");
                var result = await base.GetByIdAsync(id, includes);
                if (result != null)
                    _logger.LogInformation("Successfully retrieved Participant with Id {Id}", id);
                else
                    _logger.LogWarning("Participant with Id {Id} was not found", id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve the Participant with Id {id} from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
