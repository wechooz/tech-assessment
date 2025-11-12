using System.Linq.Expressions;

namespace WeChooz.TechAssessment.Infrastructure.Abstraction
{
    /// <summary>
    /// Generic Query Repository for Read operations.
    /// </summary>
    /// <typeparam name="T">Target entity type.</typeparam>
    public interface IQueryRepository<T> where T : class
    {
        /// <summary>
        /// Returns all entities verifying the supplied predicate and optionally includes related entities.
        /// </summary>
        /// <param name="predicate">The search predicate expression.</param>
        /// <param name="includes">Related entities to be included.</param>
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>>? predicate = null, params Expression<Func<T, object>>[] includes);

        /// <summary>
        /// Returns the entity having the supplied ID if it exists and optionally includes related entities.
        /// </summary>
        /// <param name="id">Target entity ID.</param>
        /// <param name="includes">Related entities to be included.</param>
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
    }
}
