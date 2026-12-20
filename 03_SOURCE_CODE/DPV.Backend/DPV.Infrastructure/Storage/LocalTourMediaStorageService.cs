using DPV.Application.Common.Exceptions;
using DPV.Application.Common.Interfaces;

namespace DPV.Infrastructure.Storage;

/// <summary>
/// Local static-file storage for Tour images during development/demo.
/// Validates size limit (5MB), extension, MIME type, and actual magic-byte file signature,
/// and assigns a random GUID filename to prevent path traversal or collisions.
/// </summary>
public sealed class LocalTourMediaStorageService : ITourMediaStorageService
{
    public const long MaxFileSizeBytes = 5 * 1024 * 1024;

    private static readonly Dictionary<string, (string NormalizedExt, string CanonicalMime)> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = (".jpg", "image/jpeg"),
            [".jpeg"] = (".jpg", "image/jpeg"),
            [".png"] = (".png", "image/png"),
            [".webp"] = (".webp", "image/webp")
        };

    private static readonly HashSet<string> AllowedContentTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/jpg",
            "image/png",
            "image/webp"
        };

    private readonly string _uploadsFolder;

    public LocalTourMediaStorageService(string webRootPath)
    {
        if (string.IsNullOrWhiteSpace(webRootPath))
        {
            throw new ArgumentException("Web root path is required.", nameof(webRootPath));
        }

        _uploadsFolder = Path.Combine(webRootPath, "uploads", "tours");
    }

    public async Task<UploadedTourMediaResult> SaveTourImageAsync(
        Stream content,
        string originalFileName,
        string contentType,
        long sizeBytes,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (sizeBytes <= 0)
        {
            throw new BadRequestAppException("EMPTY_MEDIA_FILE", "File ảnh tải lên đang rỗng.");
        }

        if (sizeBytes > MaxFileSizeBytes)
        {
            throw new BadRequestAppException("MEDIA_FILE_TOO_LARGE", "Dung lượng ảnh vượt quá giới hạn tối đa 5MB.");
        }

        var ext = Path.GetExtension(originalFileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.TryGetValue(ext, out var spec))
        {
            throw new BadRequestAppException(
                "INVALID_MEDIA_EXTENSION",
                "Chỉ hỗ trợ tải lên định dạng ảnh .jpg, .jpeg, .png hoặc .webp.");
        }

        if (string.IsNullOrWhiteSpace(contentType) || !AllowedContentTypes.Contains(contentType.Trim()))
        {
            throw new BadRequestAppException(
                "INVALID_MEDIA_CONTENT_TYPE",
                "Loại MIME không hợp lệ. Chỉ chấp nhận image/jpeg, image/png hoặc image/webp.");
        }

        var header = new byte[12];
        var read = await ReadExactlyUpToAsync(content, header, cancellationToken);
        if (!MatchesMagicBytes(spec.NormalizedExt, header.AsSpan(0, read)))
        {
            throw new BadRequestAppException(
                "INVALID_MEDIA_SIGNATURE",
                "Nội dung file không khớp định dạng ảnh hợp lệ.");
        }

        Directory.CreateDirectory(_uploadsFolder);

        var fileName = $"tour-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}{spec.NormalizedExt}";
        var fullPath = Path.Combine(_uploadsFolder, fileName);

        long writtenBytes = 0;
        await using (var fs = new FileStream(fullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
        {
            await fs.WriteAsync(header.AsMemory(0, read), cancellationToken);
            writtenBytes += read;

            var buffer = new byte[81920];
            int chunk;
            while ((chunk = await content.ReadAsync(buffer, cancellationToken)) > 0)
            {
                writtenBytes += chunk;
                if (writtenBytes > MaxFileSizeBytes)
                {
                    fs.Close();
                    TryDelete(fullPath);
                    throw new BadRequestAppException("MEDIA_FILE_TOO_LARGE", "Dung lượng ảnh vượt quá giới hạn tối đa 5MB.");
                }

                await fs.WriteAsync(buffer.AsMemory(0, chunk), cancellationToken);
            }
        }

        return new UploadedTourMediaResult(
            Url: $"/uploads/tours/{fileName}",
            FileName: fileName,
            ContentType: spec.CanonicalMime,
            SizeBytes: writtenBytes);
    }

    private static async Task<int> ReadExactlyUpToAsync(Stream stream, byte[] buffer, CancellationToken ct)
    {
        var total = 0;
        while (total < buffer.Length)
        {
            var n = await stream.ReadAsync(buffer.AsMemory(total, buffer.Length - total), ct);
            if (n == 0)
            {
                break;
            }
            total += n;
        }
        return total;
    }

    private static bool MatchesMagicBytes(string normalizedExt, ReadOnlySpan<byte> header)
    {
        return normalizedExt switch
        {
            ".jpg" => header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => header.Length >= 8
                      && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                      && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".webp" => header.Length >= 12
                       && header[0] == (byte)'R' && header[1] == (byte)'I' && header[2] == (byte)'F' && header[3] == (byte)'F'
                       && header[8] == (byte)'W' && header[9] == (byte)'E' && header[10] == (byte)'B' && header[11] == (byte)'P',
            _ => false
        };
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch
        {
            // Ignore best-effort cleanup errors.
        }
    }
}
