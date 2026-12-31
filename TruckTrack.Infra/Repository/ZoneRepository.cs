
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repository
{
    public class ZoneRepository : IZoneRepository
    {
        private readonly AppDbContext _context;

        public ZoneRepository(AppDbContext context)
        {
            _context = context;
        }

        // Retrieves a zone by its ID from the database.
        public async Task<Zone?> GetByIdAsync(int id)
        {
            return await _context.Zones
                .FirstOrDefaultAsync(z => z.Id == id);
        }


        // Retrieves zones using pagination.
        public async Task<PagedResult<Zone>> GetAllAsync(int page, int pageSize)
        {
            // Get the total number of zones.
            var totalCount = await _context.Zones.CountAsync();

            // Get only the zones required for the requested page.
            var zones = await _context.Zones
                .OrderBy(z => z.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Return the zones with pagination information.
            return new PagedResult<Zone>(
                zones,
                page,
                pageSize,
                totalCount
            );
        }

        // Adds a new zone to the database context.
        public async Task AddAsync(Zone zone)
        {
            await _context.Zones.AddAsync(zone);
        }

        // Marks an existing zone as modified.
        public void Update(Zone zone)
        {
            _context.Zones.Update(zone);
        }

        // Marks a zone for deletion from the database.
        public void Delete(Zone zone)
        {
            _context.Zones.Remove(zone);
        }

        // Checks whether a customer with the given ID exists.
        public async Task<bool> CustomerExistsAsync(int customerId)
        {
            return await _context.Customers
                .AnyAsync(c => c.Id == customerId);
        }

        // Checks whether a zone is associated with any trip stops.
        public async Task<bool> HasTripStopsAsync(int zoneId)
        {
            return await _context.TripStops
                .AnyAsync(ts => ts.ZoneId == zoneId);
        }

        // Saves all pending changes to the database.
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<List<Zone>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var distinctIds = ids.Distinct().ToList();
            return await _context.Zones
                .Where(z => distinctIds.Contains(z.Id))
                .ToListAsync();
        }
        public Task<List<Zone>> GetRestrictedAsync()
    => _context.Zones.AsNoTracking().Where(z => z.Type == ZoneType.Restricted).ToListAsync();

    }
}
