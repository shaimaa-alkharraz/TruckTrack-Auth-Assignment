using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Truck
    {
        public int Id { get; set; }

        public string PlateNumber { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public decimal CapacityTons { get; set; }

        public TruckStatus Status { get; set; }
            = TruckStatus.Available;

        public string? PhotoUrl { get; set; }

        public ICollection<Trip> Trips { get; set; }
            = new List<Trip>();
    }
}
