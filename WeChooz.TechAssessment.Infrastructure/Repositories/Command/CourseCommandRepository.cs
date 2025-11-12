using Microsoft.Extensions.Logging;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Command
{
    public interface ICourseCommandRepository : ICommandRepository<Course> { }

    /// <summary>
    /// Defines <see cref="Course"/> Write operations
    /// </summary>
    public class CourseCommandRepository : CommandRepository<Course>, ICourseCommandRepository
    {
        public CourseCommandRepository(TrainingContext context, ILogger<CommandRepository<Course>> logger) : base(context, logger)
        {

        }

        /// <summary>
        /// Inserts the provided course in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task AddAsync(Course entity)
        {
            try
            {
                _logger.LogDebug($"Starting insertion of new Course {entity.Name} in database...");
                await base.AddAsync(entity);
                _logger.LogInformation($"Course {entity.Name} successfuly added.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the course in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Updates the provided course in the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Update(Course entity)
        {
            try
            {
                _logger.LogDebug($"Starting update of Course {entity.Name} in database...");
                await base.Update(entity);
                _logger.LogInformation($"Course {entity.Name} successfuly updated.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to save the course in database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Deletes the provided course from the database.
        /// </summary>
        /// <param name="entity"></param>
        public override async Task Remove(Course entity)
        {
            try
            {
                _logger.LogDebug($"Starting delete of Course {entity.Name} from database...");
                await base.Remove(entity);
                _logger.LogInformation($"Course {entity.Name} successfuly deleted.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    $"An error occured while attempting to remove the course from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
