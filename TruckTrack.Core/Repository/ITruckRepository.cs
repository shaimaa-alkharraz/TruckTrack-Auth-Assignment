
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repository
{
    public interface ITruckRepository
    {
        IQueryable<Truck> Query();

        Task<Truck?> GetByIdAsync(int id);

        Task<bool> PlateExistsAsync(
            string plateNumber, int? excludeId = null);

        Task<bool> HasTripsAsync(int truckId);

        Task AddAsync(Truck truck);

        void Delete(Truck truck);

        Task SaveChangesAsync();
    }
}
