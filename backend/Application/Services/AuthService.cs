using Microsoft.EntityFrameworkCore;
using Quick_Dish.Models;
using Quick_Dish.Requests.Auth;

namespace Quick_Dish.Application.Services
{
    public interface IAuthService
    {
        Task<User> RegisterAsync(RegisterRequest request);
        Task<User?> LoginAsync(LoginRequest request);
        Task<User?> ChangePasswordAsync(ChangePasswordRequest request);
        Task<User?> GetByIdAsync(long id);
    }

    public class AuthService : IAuthService
    {
        private readonly DemoDbContext _context;

        public AuthService(DemoDbContext context)
        {
            _context = context;
        }

        public async Task<User> RegisterAsync(RegisterRequest request)
        {
            var exists = await _context.Users.AnyAsync(u => u.Email == request.Email && u.DeletedAt == null);
            if (exists) throw new InvalidOperationException("Email is already registered.");

            var now = DateTime.UtcNow;
            var user = new User
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone,
                Password = request.Password,
                Status = true,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return await _context.Users
                .Include(u => u.Employee)
                .FirstAsync(u => u.Id == user.Id);
        }

        public async Task<User?> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.DeletedAt == null);
            if (user == null || user.Password != request.Password)
                return null;

            return user;
        }

        public async Task<User?> ChangePasswordAsync(ChangePasswordRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.UserId && u.DeletedAt == null);
            if (user == null) return null;

            if (user.Password != request.CurrentPassword)
                throw new InvalidOperationException("Current password is incorrect.");

            user.Password = request.NewPassword;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> GetByIdAsync(long id)
        {
            return await _context.Users
                .Include(u => u.Employee)
                .FirstOrDefaultAsync(u => u.Id == id && u.DeletedAt == null);
        }
    }
}
