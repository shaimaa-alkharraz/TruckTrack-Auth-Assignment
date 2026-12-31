
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Repository;

public interface IRoleRepository
{
    Task<List<RoleDto>> GetAllAsync();
}
