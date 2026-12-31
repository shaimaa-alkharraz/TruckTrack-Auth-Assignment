using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Security
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(User user);

    }
}
