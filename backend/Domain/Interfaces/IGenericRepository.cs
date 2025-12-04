using Quick_Dish.Models;

namespace Quick_Dish.Domain.Interfaces
{
    public interface IGenericRepository<TEntity, TKey>
        where TEntity : class, IEntityWithId<TKey>
    {
        IQueryable<TEntity> Query(params string[] includes);
        Task<TEntity?> FindAsync(TKey id, params string[] includes);
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TEntity existing, TEntity updated);
        Task DeleteAsync(TEntity entity, bool softDelete);
        Task SaveChangesAsync();
    }
}
