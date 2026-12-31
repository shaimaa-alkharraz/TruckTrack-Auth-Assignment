
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Service;

public interface IRoleService
{
    Task<List<RoleDto>> GetAllAsync();
}
