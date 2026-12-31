using Microsoft.EntityFrameworkCore;
using Npgsql;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Repository;
using TruckTrack.Infra.Data;
using static TruckTrack.Core.DTOs.TripReportDto;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infrastructure.Repositories;

public class TripRepository(AppDbContext db) : ITripRepository
{
    public Task<Trip?> GetByIdAsync(int id)
     => db.Trips.FirstOrDefaultAsync(t => t.Id == id);

    public Task<Trip?> GetByIdWithDetailsAsync(int id)
        => db.Trips
            .AsNoTracking()
            .Include(t => t.Truck)
            .Include(t => t.Driver)
            .Include(t => t.Stops.OrderBy(s => s.Sequence))
                .ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ReferenceExistsAsync(string reference)
        => db.Trips.AnyAsync(t => t.Reference.ToLower() == reference.ToLower());

    public Task<bool> IsTruckBusyAsync(int truckId, int excludeTripId)
        => db.Trips.AnyAsync(t =>
            t.TruckId == truckId
            && t.Id != excludeTripId
            && (t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit));

    public void Update(Trip trip)
    {
        db.Trips.Update(trip);
        db.SaveChanges();
    }

    public Task<bool> IsDriverBusyAsync(
        int driverId,
        int? excludeTripId = null,
        CancellationToken cancellationToken = default)
    {
        var trips = db.Trips.Where(t => t.DriverId == driverId);

        if (excludeTripId is int tripId)
        {
            trips = trips.Where(t => t.Id != tripId);
        }

        return trips.AnyAsync(
            t => t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit,
            cancellationToken);
    }

    public async Task AddAsync(Trip trip)
    {
        try
        {
            await db.Trips.AddAsync(trip);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("A trip with the same reference already exists");
        }
    }
    public Task<List<TripReportRow>> GetReportRowsAsync(DateTime from, DateTime toExclusive)
    => db.Trips.AsNoTracking()
        .Where(t => t.PlannedStart >= from && t.PlannedStart < toExclusive)
        .OrderBy(t => t.PlannedStart)
        .Select(t => new TripReportRow(
            t.Reference, t.CustomerName,
            t.Truck != null ? t.Truck.PlateNumber : null,
            t.Driver != null ? t.Driver.FullName : null,
            t.PlannedStart, t.ExpectedArrival, t.StartedAt, t.DeliveredAt,
            t.Status, t.Alerts.Count,
            t.LocationPings.OrderBy(p => p.RecordedAt)
                .Select(p => new GeoPoint(p.Latitude, p.Longitude)).ToList()))
        .ToListAsync();

    public async Task<(List<Trip> Items, int TotalCount)> GetListAsync(TripListQuery query)
    {
        var tripsQuery = db.Trips
    .AsNoTracking()
    .Include(t => t.Truck)
    .Include(t => t.Driver)
    .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Reference))
            tripsQuery = tripsQuery.Where(t => t.Reference.ToLower().Contains(query.Reference.ToLower()));

        if (query.Status.HasValue)
            tripsQuery = tripsQuery.Where(t => t.Status == query.Status.Value);

        if (query.CustomerId.HasValue)
            tripsQuery = tripsQuery.Where(t => t.CustomerId == query.CustomerId.Value);

        if (query.TruckId.HasValue)
            tripsQuery = tripsQuery.Where(t => t.TruckId == query.TruckId.Value);

        if (query.DriverId.HasValue)
            tripsQuery = tripsQuery.Where(t => t.DriverId == query.DriverId.Value);

        var totalCount = await tripsQuery.CountAsync();

        var items = await tripsQuery
            .Include(t=>t.Truck)
            .Include(t=>t.Driver)
            .Include (t=>t.Customer)
            .OrderByDescending(t => t.PlannedStart)
            .ThenByDescending(t=>t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);

    }
    public Task<Trip?> GetForDriverAsync(int tripId, int driverId)
    => db.Trips
        .Include(t => t.Truck)
        .Include(t => t.Driver)
        .Include(t => t.Stops).ThenInclude(s => s.Zone)
        .FirstOrDefaultAsync(t => t.Id == tripId && t.DriverId == driverId);

    public Task<bool> HasOtherInTransitTripAsync(int tripId, int truckId, int driverId)
        => db.Trips.AnyAsync(t =>
            t.Id != tripId &&
            t.Status == TripStatus.InTransit &&
            (t.TruckId == truckId || t.DriverId == driverId));
    public Task<int> SaveChangesAsync()
    {
        return db.SaveChangesAsync();
    }



    public Task<List<LocationPing>> GetRoutePointsAsync(int tripId)
        => db.LocationPings
            .AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt)
            .ThenBy(p => p.Id)
            .ToListAsync();

    public Task<Trip?> GetByTrackingTokenAsync(string token)
     => db.Trips
         .AsNoTracking()
         .Include(t => t.Stops.OrderBy(s => s.Sequence))
             .ThenInclude(s => s.Zone)
         .Include(t => t.LocationPings
             .OrderByDescending(p => p.RecordedAt)
             .Take(1))
         .FirstOrDefaultAsync(t => t.TrackingToken == token);
}