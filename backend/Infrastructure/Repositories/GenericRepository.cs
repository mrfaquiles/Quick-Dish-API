using Microsoft.EntityFrameworkCore;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey>
        where TEntity : class, IEntityWithId<TKey>
    {
        private readonly DemoDbContext _context;
        private readonly DbSet<TEntity> _dbSet;

        public GenericRepository(DemoDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        public IQueryable<TEntity> Query(params string[] includes)
        {
            IQueryable<TEntity> query = _dbSet;
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return query;
        }

        public async Task<TEntity?> FindAsync(TKey id, params string[] includes)
        {
            if (includes is { Length: > 0 })
                return await Query(includes).FirstOrDefaultAsync(e => e.Id!.Equals(id));

            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public Task UpdateAsync(TEntity existing, TEntity updated)
        {
            _context.Entry(existing).CurrentValues.SetValues(updated);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(TEntity entity, bool softDelete)
        {
            if (softDelete && entity is ISoftDeletable<TKey> soft)
            {
                soft.DeletedAt = DateTime.UtcNow;
                if (entity is IAuditableEntity<TKey> aud)
                    aud.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                _dbSet.Remove(entity);
            }
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
