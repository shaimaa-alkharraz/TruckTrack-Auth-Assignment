using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
    //Create Customers (Name,Phone,Email)  
{
   public class CreateCustomerDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

    }
}
