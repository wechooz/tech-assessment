using Microsoft.Extensions.Logging;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Command
{
    public interface ISessionCommandRepository : ICommandRepository<Session> { }

    /// <summary>
    /// Defines <see cref="Session"/> Write operations
    /// </summary>
    public class SessionCommandRepository : CommandRepository<Session>, ISessionCommandRepository
    {
        public SessionCommandRepository(TrainingContext context, ILogger<CommandRepository<Session>> logger) : base(context, logger)
        {
            
        }

        /// <summary>
        /// Inserts the provided Session in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task AddAsync(Session entity)
        {
            try
            {
                _logger.LogDebug($"Starting insertion of new Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} in database...");
                await base.AddAsync(entity);
                _logger.LogInformation($"Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} successfuly added.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the Session in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates the provided Session in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Update(Session entity)
        {
            try
            {
                _logger.LogDebug($"Starting update of Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} in database...");
                await base.Update(entity);
                _logger.LogInformation($"Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} successfuly updated.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the Session in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes the provided Session from the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Remove(Session entity)
        {
            try
            {
                _logger.LogDebug($"Starting delete of Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} from database...");
                await base.Remove(entity);
                _logger.LogInformation($"Session {entity.Course.Name} - {entity.StartDate.ToString("dd/MM/yyyy")} successfuly deleted.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to remove the Session from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
