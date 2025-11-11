using WeChooz.TechAssessment.Domain.Entities;

namespace WeChooz.TechAssessment.Infrastructure.Abstraction
{
    /// <summary>
    /// Generic Command Repository for Write operations.
    /// </summary>
    public interface ICommandRepository<T> where T : DomainEntity
    {
        /// <summary>
        /// Inserts the provided entity in the database.
        /// </summary>
        /// <param name="entity"></param>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates the provided entity in the database.
        /// </summary>
        /// <param name="entity"></param>
        Task Update(T entity);

        /// <summary>
        /// Deleted the provided entity from the database.
        /// </summary>
        /// <param name="entity"></param>
        Task Remove(T entity);
    }
}
