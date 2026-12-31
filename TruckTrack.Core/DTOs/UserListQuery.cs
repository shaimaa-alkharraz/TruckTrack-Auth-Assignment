using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;
namespace TruckTrack.Core.DTOs
{
    public class UserListQuery : PagedQuery
    {
        public string? Role { get; set; }
        public bool? IsActive { get; set; }
    }
}