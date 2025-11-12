using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Query
{
    public interface ISessionQueryRepository : IQueryRepository<Session> { }

    /// <summary>
    /// Defines <see cref="Session"/> Read operations
    /// </summary>
    public class SessionQueryRepository : QueryRepository<Session>, ISessionQueryRepository
    {
        public SessionQueryRepository(TrainingContext context, ILogger<QueryRepository<Session>> logger) : base(context, logger)
        {

        }

        /// <summary>
        /// Returns all Sessions verifying the supplied predicate and optionally includes related entities.
        /// </summary>
        /// <param name="predicate">The search predicate expression.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<IEnumerable<Session>> GetAllAsync(Expression<Func<Session, bool>>? predicate = null, params Expression<Func<Session, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Sessions from database...");
                var result = await base.GetAllAsync(predicate, includes);
                _logger.LogInformation($"successfully retrieved {result.Count()} Sessions");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve Sessions from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Returns the Session having the supplied Id if it exists and optionally includes related entities.
        /// </summary>
        /// <param name="id">Target entity ID.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<Session?> GetByIdAsync(int id, params Expression<Func<Session, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Session with Id {id} from database...");
                var result = await base.GetByIdAsync(id, includes);
                if (result != null)
                    _logger.LogInformation("Successfully retrieved Session with Id {Id}", id);
                else
                    _logger.LogWarning("Session with Id {Id} was not found", id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve the Session with Id {id} from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
