using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Infrastructure.Context;

namespace WeChooz.TechAssessment.Infrastructure.Abstraction
{
    /// <summary>
    /// Generic Query Repository for Read operations.
    /// </summary>
    /// <typeparam name="T">Target entity type.</typeparam>
    public class QueryRepository<T> : IQueryRepository<T> where T : DomainEntity
    {
        protected TrainingContext _trainingContext;
        protected readonly ILogger<QueryRepository<T>> _logger;

        public QueryRepository(TrainingContext context, ILogger<QueryRepository<T>> logger)
        {
            _trainingContext = context;
            _logger = logger;
        }

        /// <summary>
        /// Returns all entities verifying the supplied predicate and optionally includes related entities.
        /// </summary>
        /// <param name="predicate">The search predicate expression.</param>
        /// <param name="includes">Related entities to be included.</param>
        /// <param name="query">Queryable set of entities of type T.</param>
        public virtual async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _trainingContext.Set<T>();

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }

        /// <summary>
        /// Returns the entity having the supplied ID if it exists and optionally includes related entities.
        /// </summary>
        /// <param name="id">Target entity ID.</param>
        /// <param name="includes">Related entities to be included.</param>
        /// <param name="query">Queryable set of entities of type T.</param>
        public virtual async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _trainingContext.Set<T>();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}
