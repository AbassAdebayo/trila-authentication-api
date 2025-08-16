using Domain.Entities;
using Domain.Wrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts.Repositories
{
    public interface IUserRepository
    {
        Task<User> CreateAsync(User user);
        Task<User> GetByIdAsync(Guid id);
        Task<User> GetByNameAsync(string name);
        Task<User> GetByEmailAsync(string email);
        Task<PaginatedResult<User>> ListAsync(int page, int pageSize);
        Task<PaginatedResult<User>> FilterAsync(int page, int pageSize, string filter);
        Task<User> UpdateAsync(User user);
        Task<bool> ExitsAsync(string email);
        Task DeleteAsync(User user);
        public Task<Role> GetRoleAsync(Guid roleId = default, string? roleName = null);


    }
}
