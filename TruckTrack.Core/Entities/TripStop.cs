namespace TruckTrack.Core.Entities
{
    public class TripStop
    {
        public int TripId { get; set; }
        public int ZoneId { get; set; }
        public int Sequence { get; set; }
        public DateTime? ArrivedAt { get; set; }
        public string? ReceiverName { get; set; }
        public string? PodPhotoUrl { get; set; }

       public Trip Trip { get; set; }=null!;
        public Zone Zone { get; set; } = null!;
    }
}
