using System.Collections.Generic;
using TruckTrack.Core.Enums;
using System.Text.Json.Serialization;

namespace TruckTrack.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        public int RoleId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }
        public string? LicenceNumber { get; set; }
        public DateOnly? LicenceExpiry { get; set; }
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;

        [JsonIgnore]
        public string? PasswordResetTokenHash { get; set; }

        [JsonIgnore]
        public DateTime? PasswordResetExpiresAtUtc { get; set; }

        public Role Role { get; set; } = null!;
        public ICollection<Trip> DriverTrips { get; set; } = new List<Trip>();
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Alert> HandledAlerts { get; set; } = new List<Alert>();
    }
}