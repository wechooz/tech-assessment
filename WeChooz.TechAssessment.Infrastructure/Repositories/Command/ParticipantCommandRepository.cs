using Microsoft.Extensions.Logging;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Command
{
    public interface IParticipantCommandRepository : ICommandRepository<Participant> { }

    /// <summary>
    /// Defines <see cref="Participant"/> Write operations
    /// </summary>
    public class ParticipantCommandRepository : CommandRepository<Participant>, IParticipantCommandRepository
    {
        public ParticipantCommandRepository(TrainingContext context, ILogger<CommandRepository<Participant>> logger) : base(context, logger)
        {
        }

        /// <summary>
        /// Inserts the provided Participant in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task AddAsync(Participant entity)
        {
            try
            {
                _logger.LogDebug($"Starting insertion of new Participant {entity.FirstName} {entity.LastName} in database...");
                await base.AddAsync(entity);
                _logger.LogInformation($"Participant {entity.FirstName} {entity.LastName} successfuly added.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the Participant in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates the provided Participant in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Update(Participant entity)
        {
            try
            {
                _logger.LogDebug($"Starting update of Participant {entity.FirstName} {entity.LastName} in database...");
                await base.Update(entity);
                _logger.LogInformation($"Participant {entity.FirstName} {entity.LastName} successfuly updated.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the Participant in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes the provided Participant from the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Remove(Participant entity)
        {
            try
            {
                _logger.LogDebug($"Starting delete of Participant {entity.FirstName} {entity.LastName} from database...");
                await base.Remove(entity);
                _logger.LogInformation($"Participant {entity.FirstName} {entity.LastName} successfuly deleted.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to remove the Participant from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
