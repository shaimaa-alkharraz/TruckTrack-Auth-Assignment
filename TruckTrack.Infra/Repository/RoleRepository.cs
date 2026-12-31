
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infrastructure.Repositories;

public class RoleRepository(AppDbContext db)
    : IRoleRepository
{
    public Task<List<RoleDto>> GetAllAsync()
    {
        return db.Roles
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .Select(r => new RoleDto(r.Id, r.Name))
            .ToListAsync();
    }
}
