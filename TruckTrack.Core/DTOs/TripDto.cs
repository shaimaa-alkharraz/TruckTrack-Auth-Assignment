using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{

    public record CreateTripRequest(
int CustomerId,
 string CustomerName,
 string CustomerPhone,
 string CustomerEmail,
string Reference,
DateTime PlannedStart,
DateTime ExpectedArrival,
IReadOnlyList<CreateTripStopRequest>? Stops = null
);

    public record AssignTripRequest(
        int TruckId,
        int DriverId
    );

    public record CreateTripStopRequest(
        int ZoneId
    );

    public record TripResponseDto(
 int Id,
 string Reference,
 string Status,
 int CustomerId,
 string CustomerName,
 string CustomerPhone,
 string CustomerEmail,
 DateTime PlannedStart,
 DateTime ExpectedArrival,
 DateTime? StartedAt,
 DateTime? DeliveredAt,
 DateTime? CompletedAt,
 string? CancelReason,
 int? TruckId,
 string? TruckPlateNumber,
 int? DriverId,
 string? DriverName,
 string TrackingToken,
 IReadOnlyList<TripStopDto>? Stops = null
)
    {
        public IReadOnlyList<TripStopDto> Stops { get; init; } = Stops ?? [];
    }
    public record TripStopDto(
        int ZoneId,
        string ZoneName,
        string ZoneType,
        double Latitude,
        double Longitude,
        double RadiusMeters,
        int Sequence,
        DateTime? ArrivedAt,
        string? ReceiverName,
        string? PodPhotoUrl
    );
    public record CancelTripRequest(string? Reason);

    public class TripListQuery : PagedQuery
    {
        public TripStatus? Status { get; set; }
        public string? Reference { get; set; }
        public int? CustomerId { get; set; }
        public int? DriverId { get; set; }
        public int? TruckId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public record RecordPodRequest(string? ReceiverName);

    public record DriverTripStatusDto(
        int Id, TripStatus Status, DateTime? StartedAt, DateTime? DeliveredAt);

    public record PodResponseDto(
        int TripId, int ZoneId, string ReceiverName, string PodPhotoUrl, TripStatus TripStatus);


    public record TripListItemDto(
        int Id, string Reference, string CustomerName, TripStatus Status,
        DateTime PlannedStart, DateTime ExpectedArrival,
        int? TruckId, string? TruckPlate, int? DriverId, string? DriverName);

    public record TripAlertDto(
        int Id, AlertType Type, string Message, AlertStatus Status, DateTime CreatedAt);



}
