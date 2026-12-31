using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Realtime;
using TruckTrack.Core.Repository;
using TruckTrack.Core.Service;
using TruckTrack.Core.Mappings;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Service
{
   public class PingService(
    ITripRepository tripRepo,
    ILocationPingRepository pingRepo,
    IZoneRepository zoneRepo,
    IAlertsRepository alertRepo,
    IUserRepository userRepo,
    INotificationService notificationService,
    IRealtimeNotifier realtimeNotifier,
    IValidator<PingRequest> validator) : IPingService
{
    private const double SpeedLimitKmh = 90;
    private static readonly TimeSpan AlertCooldown = TimeSpan.FromMinutes(5);

    public async Task<PingResponseDto> RecordAsync(int driverId, int tripId, PingRequest request)
    {
        await validator.ValidateAndThrowAsync(request);

        var trip = await tripRepo.GetForDriverAsync(tripId, driverId)   // tracked + Stops→Zone
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.Status != TripStatus.InTransit)
            throw new BadRequestException(
                $"Pings are accepted only for InTransit trips (current status: {trip.Status}).");

        var now = DateTime.UtcNow;

        pingRepo.Add(new LocationPing
        {
            TripId = trip.Id,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SpeedKmh = request.SpeedKmh,
            RecordedAt = now
        });

        // FR-19: arrival by Haversine
        var arrived = trip.Stops
            .Where(s => s.ArrivedAt is null &&
                GeoHelper.HaversineMeters(request.Latitude, request.Longitude,
                    s.Zone.Latitude, s.Zone.Longitude) <= s.Zone.RadiusMeters)
            .ToList();
        foreach (var stop in arrived) stop.ArrivedAt = now;

        // FR-21: alerts (no duplicate of the same type within 5 minutes)
        var newAlerts = new List<Alert>();

        if (request.SpeedKmh > SpeedLimitKmh &&
            !await alertRepo.HasRecentAsync(trip.Id, AlertType.Speeding, now - AlertCooldown))
            newAlerts.Add(NewAlert(trip.Id, AlertType.Speeding,
                $"Speeding: {request.SpeedKmh:0} km/h on trip {trip.Reference}.", request, now));

        var restricted = await zoneRepo.GetRestrictedAsync();
        var inside = restricted.FirstOrDefault(z =>
            GeoHelper.HaversineMeters(request.Latitude, request.Longitude, z.Latitude, z.Longitude) <= z.RadiusMeters);

        if (inside is not null &&
            !await alertRepo.HasRecentAsync(trip.Id, AlertType.RestrictedZone, now - AlertCooldown))
            newAlerts.Add(NewAlert(trip.Id, AlertType.RestrictedZone,
                $"Trip {trip.Reference} entered restricted zone '{inside.Name}'.", request, now));

        foreach (var alert in newAlerts) await alertRepo.AddAsync(alert);

        await pingRepo.SaveChangesAsync();   // ping + stops + alerts in one save

        // notifications (after the save)
        foreach (var stop in arrived)
            await NotifyDispatchersAsync("Stop Arrived",
                $"Trip {trip.Reference} arrived at '{stop.Zone.Name}'.");

        foreach (var alert in newAlerts)
            await NotifyDispatchersAsync("New Alert", alert.Message);

            await realtimeNotifier.BroadcastPingAsync(new LivePingDto(
        trip.Id, trip.Reference,
        trip.Truck!.Id, trip.Truck.PlateNumber,
        trip.Driver!.Id, trip.Driver.FullName,
        request.Latitude, request.Longitude, request.SpeedKmh, now));

            foreach (var alert in newAlerts)
                await realtimeNotifier.BroadcastAlertAsync(alert.ToDto());

            return new PingResponseDto(trip.Id, now,
            arrived.Select(s => s.ZoneId).ToList(),
            newAlerts.Select(a => a.Type.ToString()).ToList());
    }

    private static Alert NewAlert(int tripId, AlertType type, string message, PingRequest p, DateTime now) => new()
    {
        TripId = tripId, Type = type, Message = message,
        Latitude = p.Latitude, Longitude = p.Longitude,
        Status = AlertStatus.Open, CreatedAt = now
    };

    private async Task NotifyDispatchersAsync(string title, string message)
    {
        foreach (var d in await userRepo.GetUsersByRoleAsync("Dispatcher"))
            await notificationService.CreateAsync(d.Id, title, message);
    }
}
}