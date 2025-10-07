namespace WeChooz.TechAssessment.Web.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();

        Task<T?> GetByIdAsync(int id);

        Task<int> AddAsync(T entity);

        Task<bool> UpdateAsync(T entity);

        Task<bool> DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<IEnumerable<T>> GetPagedAsync(int page, int pageSize);

        Task<int> GetCountAsync();
    }
}
