using NashGame.Domain.EntityBase;

namespace NashGame.DataAccess.Repositories.Abstract
{
    public interface IGenericRepository<T> where T : class, IEntity, new()
    {
        Task<T> AddAsync(T entity);
        Task<T?> GetByIdAsync(int id);
        Task UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
