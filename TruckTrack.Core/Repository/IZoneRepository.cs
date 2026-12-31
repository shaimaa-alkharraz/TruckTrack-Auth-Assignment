
using TruckTrack.Core.Entities;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Repository
{
    public interface IZoneRepository
    {
        Task<Zone?> GetByIdAsync(int id);
        Task<List<Zone>> GetByIdsAsync(IEnumerable<int> ids);

        Task<PagedResult<Zone>> GetAllAsync(int page, int pageSize);

        Task AddAsync(Zone zone);

        void Update(Zone zone);

        void Delete(Zone zone);

        Task<bool> CustomerExistsAsync(int customerId);

        Task<bool> HasTripStopsAsync(int zoneId);

        Task SaveChangesAsync();
        Task<List<Zone>> GetRestrictedAsync();

    }
}
