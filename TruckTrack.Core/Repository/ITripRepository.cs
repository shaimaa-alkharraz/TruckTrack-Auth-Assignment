using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using static TruckTrack.Core.DTOs.TripReportDto;

namespace TruckTrack.Core.Repository
{
    public interface ITripRepository
    {
        Task<Trip?> GetByIdAsync(int id);

        Task<Trip?> GetByIdWithDetailsAsync(int id);

        Task<Trip?> GetByTrackingTokenAsync(string token);
        void Update(Trip trip);
        Task<(List<Trip> Items, int TotalCount)> GetListAsync(TripListQuery query);

        Task<List<LocationPing>> GetRoutePointsAsync(int tripId);
        Task<bool> ReferenceExistsAsync(string reference);

        Task<bool> IsTruckBusyAsync(int truckId, int excludeTripId);

        Task<bool> IsDriverBusyAsync(
            int driverId,
            int? excludeTripId = null,
            CancellationToken cancellationToken = default);

        Task AddAsync(Trip trip);
        Task<Trip?> GetForDriverAsync(int tripId, int driverId);
        Task<bool> HasOtherInTransitTripAsync(int tripId, int truckId, int driverId);
        Task<int> SaveChangesAsync();
       Task<List<TripReportRow>> GetReportRowsAsync(DateTime from, DateTime toExclusive);
        

    }
}