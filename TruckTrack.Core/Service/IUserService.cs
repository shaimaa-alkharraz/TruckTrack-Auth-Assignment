using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Service
{
    public interface IUserService
    {
        Task<PagedResult<UserListItemDto>> GetListAsync(
            UserListQuery query,
            CancellationToken cancellationToken = default);

        Task<UserDetailsDto> GetByIdAsync(int id);

        Task UpdateRoleAsync(int id, int roleId, int adminId, CancellationToken cancellationToken = default);

        Task SetActiveAsync(int id, bool isActive, int adminId, CancellationToken cancellationToken = default);
        Task<List<ActiveDriverDto>> GetActiveDriversAsync(
    CancellationToken cancellationToken = default);
    }
}