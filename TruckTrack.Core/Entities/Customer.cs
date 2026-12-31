namespace TruckTrack.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public ICollection<Zone> Zones { get; set; }
            = new List<Zone>();

        public ICollection<Trip> Trips { get; set; }
            = new List<Trip>();
    }
}