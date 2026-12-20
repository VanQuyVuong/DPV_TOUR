namespace DPV.Application.Common.Interfaces;

public sealed record UploadedTourMediaResult(
    string Url,
    string FileName,
    string ContentType,
    long SizeBytes);

public interface ITourMediaStorageService
{
    Task<UploadedTourMediaResult> SaveTourImageAsync(
        Stream content,
        string originalFileName,
        string contentType,
        long sizeBytes,
        CancellationToken cancellationToken = default);
}
