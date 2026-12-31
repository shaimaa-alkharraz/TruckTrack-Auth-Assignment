using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Trip
    {
        public int Id { get; set; }
        public string Reference { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int? TruckId { get; set; }
        public int? DriverId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public DateTime PlannedStart { get; set; } = DateTime.UtcNow;
        public DateTime ExpectedArrival { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public TripStatus Status { get; set; }
        public string TrackingToken { get; set; } = string.Empty;
        public string? CancelReason { get; set; }
        public Customer? Customer { get; set; }
        public Truck? Truck { get; set; }
        public User? Driver { get; set; }
        public ICollection<TripStop> Stops { get; set; } = [];
        public ICollection<LocationPing> LocationPings { get; set; } = [];
        public ICollection<Alert> Alerts { get; set; } = [];



    }
}
