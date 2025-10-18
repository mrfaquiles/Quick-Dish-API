using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController<TEntity> : ControllerBase

        where TEntity : class, IEntityWithId
    {
        protected readonly DemoDbContext _context;
        protected readonly DbSet<TEntity> _dbSet; 

        public BaseApiController(DemoDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<TEntity>();
        }

        [HttpGet]
        public virtual async Task<ActionResult<IEnumerable<TEntity>>> GetItems()
        {
            return await _dbSet.ToListAsync();
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TEntity>> GetItem(int id)
        {
            var item = await _dbSet.FindAsync(id);

            if (item == null)
            {
                return NotFound(); 
            }
            return Ok(item);
        }

        [HttpPost]
        public virtual async Task<ActionResult<TEntity>> PostItem(TEntity item)
        {
            _dbSet.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> PutItem(int id, TEntity item)
        {
            if (id != item.Id)
            {
                return BadRequest("ID da URL não bate com o ID do item.");
            }

            _context.Entry(item).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_dbSet.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public virtual async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _dbSet.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            _dbSet.Remove(item);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}