
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;

namespace TruckTrack.Infra.Service;

public class RoleService(IRoleRepository repository)
    : IRoleService
{
    public Task<List<RoleDto>> GetAllAsync()
    {
        return repository.GetAllAsync();
    }
}
