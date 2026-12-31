
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repository
{
    public class TruckRepository : ITruckRepository
    {
        private readonly AppDbContext _db;

        public TruckRepository(AppDbContext db)
        {
            _db = db;
        }

        public IQueryable<Truck> Query()
        {
            return _db.Set<Truck>().AsNoTracking();
        }

        public async Task<Truck?> GetByIdAsync(int id)
        {
            return await _db.Set<Truck>()
                .FindAsync(id);
        }

        public async Task<bool> PlateExistsAsync(
            string plateNumber, int? excludeId = null)
        {
            var plate = plateNumber.Trim().ToLower();

            return await _db.Set<Truck>().AnyAsync(t =>
                t.PlateNumber.ToLower() == plate &&
                (!excludeId.HasValue || t.Id != excludeId.Value));
        }

        public async Task<bool> HasTripsAsync(int truckId)
        {
            return await _db.Set<Trip>()
                .AnyAsync(t => t.TruckId == truckId);
        }

        public async Task AddAsync(Truck truck)
        {
            await _db.Set<Truck>().AddAsync(truck);
        }

        public void Delete(Truck truck)
        {
            _db.Set<Truck>().Remove(truck);
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
