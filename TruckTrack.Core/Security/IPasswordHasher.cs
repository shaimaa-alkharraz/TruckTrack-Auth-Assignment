using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Security
{
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string hash);
    }
}
