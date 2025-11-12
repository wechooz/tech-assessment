using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Abstraction;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Repositories.Query
{
    public interface ICourseQueryRepository : IQueryRepository<Course> { }

    /// <summary>
    /// Defines <see cref="Course"/> Read operations
    /// </summary>
    public class CourseQueryRepository : QueryRepository<Course>, ICourseQueryRepository
    {
        public CourseQueryRepository(TrainingContext context, ILogger<QueryRepository<Course>> logger) : base(context, logger)
        {
            
        }

        /// <summary>
        /// Returns all courses verifying the supplied predicate and optionally includes related entities.
        /// </summary>
        /// <param name="predicate">The search predicate expression.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<IEnumerable<Course>> GetAllAsync(Expression<Func<Course, bool>>? predicate = null, params Expression<Func<Course, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Courses from database...");
                var result = await base.GetAllAsync(predicate, includes);
                _logger.LogInformation($"successfully retrieved {result.Count()} courses");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve courses from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }

        /// <summary>
        /// Returns the course having the supplied Id if it exists and optionally includes related entities.
        /// </summary>
        /// <param name="id">Target entity ID.</param>
        /// <param name="includes">Related entities to be included.</param>
        public override async Task<Course?> GetByIdAsync(int id, params Expression<Func<Course, object>>[] includes)
        {
            try
            {
                _logger.LogDebug($"Starting retrieval of Course with Id {id} from database...");
                var result = await base.GetByIdAsync(id, includes);
                if (result != null)
                    _logger.LogInformation("Successfully retrieved Course with Id {Id}", id);
                else
                    _logger.LogWarning("Course with Id {Id} was not found", id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                   $"An error occured while attempting to retrieve the Course with Id {id} from database {ex.Message} {ex.InnerException?.Message}");
                throw;
            }
        }
    }
}
