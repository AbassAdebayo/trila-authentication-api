using Domain.Contracts.Repositories;
using Domain.Entities;
using Domain.Wrapper;
using Infrastructure.Context;
using Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<User> CreateAsync(User user)
        {
            await _context.Users.AddAsync(user);
            return user;
        }

        public Task DeleteAsync(User user)
        {
            _context.Entry(user).State = EntityState.Deleted;
            return  Task.FromResult(true);
        }

        public async Task<bool> ExitsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<PaginatedResult<User>> FilterAsync(int page, int pageSize, string filter)
        {
            return await _context.Users.Select(u => new User { FirstName = u.FirstName ?? null, LastName = u.LastName ?? null, Email = u.Email ?? " " })
                .Where(u => filter == null || u.FirstName.Contains(filter) || u.LastName.Contains(filter)
                        || u.Email.Contains(filter)).OrderBy(c => c.LastName)
                .AsNoTracking()
                .ToPaginatedResultListAsync(page, pageSize);
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users
                 .Include(user => user.Roles)
                 .ThenInclude(role => role.Role)
                 .SingleOrDefaultAsync(user => user.Email == email);
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
           return await _context.Users
                 .Include(user => user.Roles)
                 .ThenInclude(role => role.Role)
                 .SingleOrDefaultAsync(user => user.Id == id);
        }

        public async Task<User> GetByNameAsync(string name)
        {
            return await _context.Users
                .Include(user => user.Roles)
                .ThenInclude(role => role.Role)
                .SingleOrDefaultAsync(user => user.FirstName == name || user.LastName == name);
        }

        public async Task<PaginatedResult<User>> ListAsync(int page, int pageSize)
        {
            return await _context.Users.Select(u => new User { FirstName = u.FirstName ?? null, LastName = u.LastName ?? null, Email = u.Email ?? " " })
                .AsNoTracking()
                .ToPaginatedResultListAsync(page, pageSize);
        }

        public Task<User> UpdateAsync(User user)
        {
            _context.Entry(user).State = EntityState.Modified;
            return Task.FromResult(user);
        }

        public async Task<Role> GetRoleAsync(Guid roleId = default, string? roleName = null)
        {
            return await _context.Roles
                .SingleOrDefaultAsync(role => role.Id == roleId || role.Name == roleName);
        }
    }
}
