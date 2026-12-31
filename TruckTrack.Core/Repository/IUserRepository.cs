using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repository
{
    public interface IUserRepository
    {
        Task<bool> RoleExistsAsync(
    int roleId,
    CancellationToken cancellationToken = default);
        Task<List<User>> GetActiveDriversAsync(
    CancellationToken cancellationToken = default);
        Task<User?> GetByIdWithRoleAsync(int id, CancellationToken cancellationToken = default);

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        Task<User?> GetByEmailAsync(string email);

        Task<User?> CreateAsync(User user);

        // Get all active users who have a specific role
        Task<List<User>> GetUsersByRoleAsync(string roleName);
        Task<(List<User> Items, int TotalCount)> GetListAsync(
            UserListQuery query,
            CancellationToken cancellationToken = default);
        Task SaveChangesAsync();
    }
}