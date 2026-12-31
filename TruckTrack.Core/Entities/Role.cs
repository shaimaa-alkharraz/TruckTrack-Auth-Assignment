using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Role
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();

        public RoleName UserRole { get; set; } = RoleName.Driver;
    }
}
