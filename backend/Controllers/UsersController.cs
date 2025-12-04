using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Quick_Dish.Models;
using Quick_Dish.Requests.Users;
using System.Text.Json;
using System.Text;
using System.IO;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly DemoDbContext _context;

        public UsersController(DemoDbContext context)
        {
            _context = context;
        }

        private IQueryable<User> BuildQuery() =>
            _context.Users
                .Where(u => u.DeletedAt == null)
                .Include(u => u.Employee);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers([FromQuery(Name = "is_employee")] bool? isEmployee = null)
        {
            var query = BuildQuery();
            if (isEmployee.HasValue)
            {
                if (isEmployee.Value)
                    query = query.Where(u => u.Employee != null);
                else
                    query = query.Where(u => u.Employee == null);
            }

            var users = await query.ToListAsync();
            return Ok(users);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<User>> GetUser(long id)
        {
            var user = await BuildQuery().FirstOrDefaultAsync(u => u.Id == id);
            return user == null ? NotFound() : Ok(user);
        }

        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            var now = DateTime.UtcNow;
            user.CreatedAt = now;
            user.UpdatedAt = now;

            if (!string.IsNullOrWhiteSpace(user.AvatarBase64))
                user.Avatar = user.AvatarBase64;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var created = await BuildQuery().FirstAsync(u => u.Id == user.Id);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, created);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutUser(long id, UserUpdateDto dto)
        {
            if (dto.Id.HasValue && dto.Id.Value != id) return BadRequest();

            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
            if (existing == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Name)) existing.Name = dto.Name;
            if (!string.IsNullOrWhiteSpace(dto.Email)) existing.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.Phone)) existing.Phone = dto.Phone;
            if (dto.Status.HasValue) existing.Status = dto.Status;
            if (!string.IsNullOrWhiteSpace(dto.AvatarBase64))
                existing.Avatar = dto.AvatarBase64;

            if (!string.IsNullOrWhiteSpace(dto.Password))
                existing.Password = dto.Password;

            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var updated = await BuildQuery().FirstAsync(u => u.Id == id);
            return Ok(updated);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteUser(long id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
            if (user == null) return NotFound();

            user.DeletedAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
