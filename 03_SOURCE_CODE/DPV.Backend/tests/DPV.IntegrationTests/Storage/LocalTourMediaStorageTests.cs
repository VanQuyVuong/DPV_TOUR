using DPV.Application.Common.Exceptions;
using DPV.Infrastructure.Storage;

namespace DPV.IntegrationTests.Storage;

public sealed class LocalTourMediaStorageTests
{
    private static readonly byte[] ValidPngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52
    ];

    private static readonly byte[] ValidJpegBytes =
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46
    ];

    [Fact]
    public async Task SaveTourImageAsync_SavesValidPngAndJpeg_WithRandomFileName()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"dpv_media_test_{Guid.NewGuid():N}");
        try
        {
            var svc = new LocalTourMediaStorageService(tempRoot);

            await using var pngStream = new MemoryStream(ValidPngBytes);
            var pngRes = await svc.SaveTourImageAsync(pngStream, "../../evil-name.png", "image/png", ValidPngBytes.Length);
            Assert.StartsWith("/uploads/tours/tour-", pngRes.Url);
            Assert.EndsWith(".png", pngRes.Url);
            Assert.Equal("image/png", pngRes.ContentType);
            Assert.True(File.Exists(Path.Combine(tempRoot, "uploads", "tours", pngRes.FileName)));

            await using var jpgStream = new MemoryStream(ValidJpegBytes);
            var jpgRes = await svc.SaveTourImageAsync(jpgStream, "photo.jpeg", "image/jpeg", ValidJpegBytes.Length);
            Assert.EndsWith(".jpg", jpgRes.Url);
            Assert.True(File.Exists(Path.Combine(tempRoot, "uploads", "tours", jpgRes.FileName)));
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }

    [Fact]
    public async Task SaveTourImageAsync_RejectsSpoofedHeader_OversizedAndDisallowedExtensions()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), $"dpv_media_reject_{Guid.NewGuid():N}");
        try
        {
            var svc = new LocalTourMediaStorageService(tempRoot);

            // Spoofed PNG bytes claiming to be .png
            var fakeBytes = "NOT_A_REAL_PNG_FILE"u8.ToArray();
            await using var spoofStream = new MemoryStream(fakeBytes);
            var spoofEx = await Assert.ThrowsAsync<BadRequestAppException>(() =>
                svc.SaveTourImageAsync(spoofStream, "spoof.png", "image/png", fakeBytes.Length));
            Assert.Equal("INVALID_MEDIA_SIGNATURE", spoofEx.ErrorCode);

            // Disallowed extension (.svg / .exe)
            await using var svgStream = new MemoryStream("<svg></svg>"u8.ToArray());
            var extEx = await Assert.ThrowsAsync<BadRequestAppException>(() =>
                svc.SaveTourImageAsync(svgStream, "script.svg", "image/svg+xml", 11));
            Assert.Equal("INVALID_MEDIA_EXTENSION", extEx.ErrorCode);

            // Oversized > 5MB
            await using var bigStream = new MemoryStream(ValidPngBytes);
            var sizeEx = await Assert.ThrowsAsync<BadRequestAppException>(() =>
                svc.SaveTourImageAsync(bigStream, "huge.png", "image/png", LocalTourMediaStorageService.MaxFileSizeBytes + 1));
            Assert.Equal("MEDIA_FILE_TOO_LARGE", sizeEx.ErrorCode);
        }
        finally
        {
            if (Directory.Exists(tempRoot))
            {
                Directory.Delete(tempRoot, recursive: true);
            }
        }
    }
}
