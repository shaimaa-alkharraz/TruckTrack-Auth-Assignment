using System;
using System.Linq;
using System.Security.Cryptography;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Mappings
{
    public static class TripMappings
    {
        public static TripResponseDto ToDto(this Trip trip) => new(
            trip.Id,
            trip.Reference,
            trip.Status.ToString(),
            trip.CustomerId,
            trip.CustomerName,
            trip.CustomerPhone,
            trip.CustomerEmail,
            trip.PlannedStart,
            trip.ExpectedArrival,
            trip.StartedAt,
            trip.DeliveredAt,
            trip.CompletedAt,
            trip.CancelReason,
            trip.TruckId,
            trip.Truck?.PlateNumber,
            trip.DriverId,
            trip.Driver?.FullName,
            trip.TrackingToken,
            trip.Stops.OrderBy(s => s.Sequence).Select(s => s.ToDto()).ToList());

        public static TripStopDto ToDto(this TripStop stop) => new(
            stop.ZoneId,
            stop.Zone?.Name ?? string.Empty,
            stop.Zone?.Type.ToString() ?? string.Empty,
            stop.Zone?.Latitude ?? 0,
            stop.Zone?.Longitude ?? 0,
            stop.Zone?.RadiusMeters ?? 0,
            stop.Sequence,
            stop.ArrivedAt,
            stop.ReceiverName,
            stop.PodPhotoUrl);

        public static Trip ToEntity(this CreateTripRequest request, Customer customer) => new()
        {
            Reference = request.Reference.Trim(),
            CustomerId = customer.Id,

            CustomerName = PickOrDefault(request.CustomerName, customer.Name),
            CustomerPhone = PickOrDefault(request.CustomerPhone, customer.Phone),
            CustomerEmail = PickOrDefault(request.CustomerEmail, customer.Email),

            PlannedStart = ToUtc(request.PlannedStart),
            ExpectedArrival = ToUtc(request.ExpectedArrival),

            Status = TripStatus.Planned,
            TrackingToken = GenerateTrackingToken(),

            Stops = (request.Stops ?? [])
                .Select((s, index) => new TripStop { ZoneId = s.ZoneId, Sequence = index + 1 })
                .ToList()
        };

        public static TripListItemDto ToListItemDto(this Trip t) => new(
    t.Id, t.Reference, t.CustomerName, t.Status, t.PlannedStart, t.ExpectedArrival,
    t.TruckId, t.Truck?.PlateNumber, t.DriverId, t.Driver?.FullName);


        private static string PickOrDefault(string? value, string fallback)
            => string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

        private static DateTime ToUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

        private static string GenerateTrackingToken()
            => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    }
}