using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;
using System.Reflection;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController<TEntity, TKey> : ControllerBase
        where TEntity : class, IEntityWithId<TKey>
    {
        private readonly IGenericRepository<TEntity, TKey> _repository;
        private readonly ILogger<BaseApiController<TEntity, TKey>> _logger;

        protected virtual string[] IncludeRelations => Array.Empty<string>();
        protected virtual bool UseSoftDelete => false;

        protected BaseApiController(IGenericRepository<TEntity, TKey> repository, ILogger<BaseApiController<TEntity, TKey>> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        // Backward-compatible ctor to avoid changing all derived controllers.
        protected BaseApiController(IGenericRepository<TEntity, TKey> repository)
            : this(repository, NullLogger<BaseApiController<TEntity, TKey>>.Instance)
        {
        }

        protected virtual IQueryable<TEntity> BuildQuery()
        {
            var query = _repository.Query(IncludeRelations);
            if (UseSoftDelete && typeof(ISoftDeletable<TKey>).IsAssignableFrom(typeof(TEntity)))
                query = query.Cast<ISoftDeletable<TKey>>().Where(e => e.DeletedAt == null).Cast<TEntity>();
            return query;
        }

        private static void NormalizeStatus(TEntity target, TEntity? fallback, bool defaultValue = true)
        {
            var prop = target.GetType().GetProperty("Status", BindingFlags.Public | BindingFlags.Instance);
            if (prop == null) return;

            if (prop.PropertyType == typeof(bool?))
            {
                var value = (bool?)prop.GetValue(target);
                if (value == null)
                {
                    var fallbackValue = fallback == null ? (bool?)defaultValue : (bool?)prop.GetValue(fallback);
                    prop.SetValue(target, fallbackValue ?? defaultValue);
                }
            }
            else if (prop.PropertyType == typeof(bool))
            {
                // already non-nullable; nothing to do
            }
        }

        protected virtual void BeforeCreate(TEntity entity) { }
        protected virtual void AfterCreate(TEntity entity) { }
        protected virtual void BeforeUpdate(TEntity existing, TEntity updated) { }
        protected virtual void AfterUpdate(TEntity entity) { }
        protected virtual void BeforeDelete(TEntity entity) { }
        protected virtual void AfterDelete(TEntity entity) { }

        protected virtual IQueryable<TEntity> ApplyFilters(IQueryable<TEntity> query) => query;

        [HttpGet]
        public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetItems()
        {
            var query = BuildQuery();
            query = ApplyFilters(query);
            return Ok(await query.ToListAsync());
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TEntity>> GetItem(TKey id)
        {
            var item = await _repository.FindAsync(id, IncludeRelations);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public virtual async Task<ActionResult<TEntity>> PostItem(TEntity item)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Validation failed on PostItem for {Entity}: {@ModelState}", typeof(TEntity).Name, ModelState);
                return ValidationProblem(ModelState);
            }

            if (item is IAuditableEntity<TKey> auditable)
            {
                auditable.CreatedAt = DateTime.UtcNow;
                auditable.UpdatedAt = DateTime.UtcNow;
            }

            BeforeCreate(item);
            NormalizeStatus(item, null);
            await _repository.AddAsync(item);
            await _repository.SaveChangesAsync();
            AfterCreate(item);

            var created = await _repository.FindAsync(item.Id, IncludeRelations) ?? item;
            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, created);
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> PutItem(TKey id, TEntity item)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Validation failed on PutItem for {Entity} id {Id}: {@ModelState}", typeof(TEntity).Name, id, ModelState);
                return ValidationProblem(ModelState);
            }

            // Some clients may omit the id in the payload; normalize it to the route id when missing/default.
            if (!EqualityComparer<TKey>.Default.Equals(item.Id, default))
            {
                if (!id!.Equals(item.Id))
                {
                    _logger.LogWarning("Payload id mismatch on PutItem for {Entity}: route {RouteId}, payload {PayloadId}", typeof(TEntity).Name, id, item.Id);
                    return BadRequest(new { message = "Payload id does not match route id." });
                }
            }
            else
            {
                item.Id = id;
            }

            var existing = await _repository.FindAsync(id, IncludeRelations);
            if (existing == null) return NotFound();

            BeforeUpdate(existing, item);
            NormalizeStatus(item, existing);

            await _repository.UpdateAsync(existing, item);
            if (existing is IAuditableEntity<TKey> auditable)
                auditable.UpdatedAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();
            AfterUpdate(existing);

            var updated = await _repository.FindAsync(id, IncludeRelations) ?? existing;
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> DeleteItem(TKey id)
        {
            var item = await _repository.FindAsync(id);
            if (item == null) return NotFound();

            BeforeDelete(item);

            await _repository.DeleteAsync(item, UseSoftDelete);

            await _repository.SaveChangesAsync();
            AfterDelete(item);

            return NoContent();
        }
    }

    public abstract class BaseApiController<TEntity> : BaseApiController<TEntity, int>
        where TEntity : class, IEntityWithId<int>
    {
        protected BaseApiController(IGenericRepository<TEntity, int> repository) : base(repository) { }
    }
}
