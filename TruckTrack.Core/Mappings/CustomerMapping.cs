using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings
{
    public static class CustomerMapping
    {
        public static CustomerDto ToDto(this Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Phone = customer.Phone,
                Email = customer.Email,
                IsActive = customer.IsActive
            };
        }
    }
}