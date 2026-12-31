using TruckTrack.Core.Storage;
using static TruckTrack.Core.Exceptions.AppExceptions;

namespace TruckTrack.Infra.Storage;

public class LocalImageService : IImageService
{
    private const long MaxBytes = 5 * 1024 * 1024;
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp"];
    private static readonly string[] AllowedFolders = ["trucks", "users", "pod"];


    private static readonly string UploadsRoot =
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

    public async Task<string> SaveImageAsync(string folder, Stream content, string fileName, long length)
    {
        if (!AllowedFolders.Contains(folder))
            throw new ArgumentException($"Unknown upload folder '{folder}'.", nameof(folder));


        if (length == 0 || length > MaxBytes)
            throw new InvalidFileException("Image must be between 1 byte and 5 MB.");

        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (!Allowed.Contains(ext))
            throw new InvalidFileException("Only jpg, jpeg, png and webp are allowed.");

        // تحقق من محتوى الملف مش من الامتداد بس
        var header = new byte[12];
        if (await content.ReadAsync(header) < 12 || !MatchesSignature(header, ext))
            throw new InvalidFileException("File content does not match image type.");
        content.Position = 0;
        var dir = Path.Combine(UploadsRoot, folder);
        Directory.CreateDirectory(dir);
        var name = $"{Guid.NewGuid():N}{ext}";

        await using var file = File.Create(Path.Combine(dir, name));
        await content.CopyToAsync(file);

        return $"/uploads/{folder}/{name}";
    }

    public void DeleteImage(string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl)) return;

        // الشكل المتوقع: /uploads/{folder}/{file}
        var parts = imageUrl.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3 || parts[0] != "uploads" || !AllowedFolders.Contains(parts[1])) return;

        var path = Path.Combine(UploadsRoot, parts[1], Path.GetFileName(parts[2]));
        try { if (File.Exists(path)) File.Delete(path); }
        catch (IOException) { /* ما بنوقف الطلب بسبب تنظيف */ }
    }

    private static bool MatchesSignature(byte[] h, string ext) => ext switch
    {
        ".jpg" or ".jpeg" => h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
        ".png" => h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47,
        ".webp" => h[0] == 'R' && h[1] == 'I' && h[2] == 'F' && h[3] == 'F'
                   && h[8] == 'W' && h[9] == 'E' && h[10] == 'B' && h[11] == 'P',
        _ => false
    };

    
}