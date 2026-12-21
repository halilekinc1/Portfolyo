namespace Portfolyo.Web.Services;

/// <summary>Saves an uploaded photo after checking its size, extension and file signature.</summary>
public static class ImageUpload
{
    public const long MaxBytes = 2 * 1024 * 1024;

    public static async Task<(string? Path, string? Error)> SaveAsync(IFormFile file, string webRoot)
    {
        if (file.Length == 0 || file.Length > MaxBytes)
        {
            return (null, "Fotoğraf en fazla 2 MB olabilir.");
        }

        var ext = System.IO.Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext is not (".jpg" or ".jpeg" or ".png" or ".webp"))
        {
            return (null, "Sadece JPG, PNG veya WEBP yükleyebilirsiniz.");
        }

        var header = new byte[12];
        await using (var stream = file.OpenReadStream())
        {
            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            if (!HasImageSignature(header.AsSpan(0, read), ext))
            {
                return (null, "Dosya geçerli bir resim değil.");
            }
        }

        var folder = System.IO.Path.Combine(webRoot, "uploads");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid():N}{(ext == ".jpeg" ? ".jpg" : ext)}";
        await using (var target = File.Create(System.IO.Path.Combine(folder, name)))
        {
            await file.CopyToAsync(target);
        }

        return ($"/uploads/{name}", null);
    }

    public static bool HasImageSignature(ReadOnlySpan<byte> h, string ext) => ext switch
    {
        ".jpg" or ".jpeg" => h.Length >= 3 && h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF,
        ".png" => h.Length >= 8 && h[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
        ".webp" => h.Length >= 12 && h[..4].SequenceEqual("RIFF"u8) && h[8..12].SequenceEqual("WEBP"u8),
        _ => false
    };

    public static void DeleteOld(string? path, string webRoot)
    {
        if (string.IsNullOrEmpty(path) || !path.StartsWith("/uploads/", StringComparison.Ordinal))
        {
            return;
        }

        var full = System.IO.Path.Combine(webRoot, "uploads", System.IO.Path.GetFileName(path));
        if (File.Exists(full))
        {
            File.Delete(full);
        }
    }
}
