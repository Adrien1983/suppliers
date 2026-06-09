namespace Suppliers.API.Repositories
{

    public interface IRepository<T> where T : class 
    { 
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(Guid id);
        Task<T> GetByIdAsync(string id);
        Task AddAsync(T entity);
        Task AddAsyncWithoutSaving(T entity);
        Task SaveAsync();
        Task UpdateAsync(T entity);
        Task DeleteAsync(Guid id);
        Task DeleteAsyncWithoutSaving(Guid id);
        Task DeleteAsync(string id);
    }
}
