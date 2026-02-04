using Microsoft.EntityFrameworkCore;
using y_box.Application.Interfaces;
using y_box.Domain.Entities;
using y_box.Infrastructure.Persistence;

namespace y_box.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var normalizedEmail = email.ToLowerInvariant();

            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);
        }

        public async Task AddAsync(User user)
        {
            user.Email = user.Email.ToLowerInvariant();
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == userId)
                .ToListAsync();
        }

        public async Task<User?> UpdateAsync(User user)
        {
            Console.WriteLine(">>> UPDATE CALLED <<<");

            var existing = await _context.Users.FirstOrDefaultAsync(x => x.Id == user.Id);

            if (existing == null)
                return null;

            existing.Username = user.Username;
            existing.PhoneNumber = user.PhoneNumber;
            existing.Email = user.Email.ToLowerInvariant();

            Console.WriteLine(_context.ChangeTracker.DebugView.LongView);

            var rows = await _context.SaveChangesAsync();
            Console.WriteLine("SAVED ROWS: " + rows);

            return existing;
        }






        public async Task<User?> DeleteAsync(int id)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(i => i.Id == id);

            if (user == null)
                return null;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return user;
        }

    }
}