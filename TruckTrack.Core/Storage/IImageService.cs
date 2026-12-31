using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Storage
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(string folder, Stream content, string fileName, long length);
        void DeleteImage(string? imageUrl);
    }
}
