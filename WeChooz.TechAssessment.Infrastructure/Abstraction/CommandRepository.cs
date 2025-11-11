using Microsoft.Extensions.Logging;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Abstraction
{
    /// <summary>
    /// Generic Command Repository for Write operations.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CommandRepository<T> : ICommandRepository<T> where T : DomainEntity
    {
        protected TrainingContext _trainingContext;
        protected readonly ILogger<CommandRepository<T>> _logger;

        public CommandRepository(TrainingContext context, ILogger<CommandRepository<T>> logger)
        {
            _trainingContext = context;
            _logger = logger;
        }

        /// <summary>
        /// Inserts the provided entity in the database.
        /// </summary>
        /// <param name="entity"></param>
        public virtual async Task AddAsync(T entity)
        {
            _trainingContext.Set<T>().Add(entity);
            await _trainingContext.SaveChangesAsync();
        }

        /// <summary>
        /// Updates the provided entity in the database.
        /// </summary>
        /// <param name="entity"></param>
        public virtual async Task Update(T entity)
        {
            _trainingContext.Set<T>().Update(entity);
            await _trainingContext.SaveChangesAsync();
        }

        /// <summary>
        /// Deleted the provided entity from the database.
        /// </summary>
        /// <param name="entity"></param>
        public virtual async Task Remove(T entity)
        {
            _trainingContext.Set<T>().Remove(entity);
            await _trainingContext.SaveChangesAsync();
        }
    }
}
