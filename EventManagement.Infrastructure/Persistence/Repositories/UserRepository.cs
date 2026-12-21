using EventManagement.Application.Abstractions.Persistence.Repositories;
using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventManagement.Infrastructure.Persistence.Repositories
{
    public class UserRepository(AppDbContext context) : IAsyncUserRepository
    {
        private readonly AppDbContext _context = context;
        public void Add(User data)
        {
            _context.Users.Add(data);
        }

        public async Task<bool> IsExistsByLoginAsync(string login, CancellationToken ct = default)
        {
            return await _context.Users.AnyAsync(u => u.Login == login, ct);
        }

        public async Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Login == login, ct);
        }
    }
}
