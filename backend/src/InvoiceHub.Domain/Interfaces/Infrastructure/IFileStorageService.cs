using InvoiceHub.Domain.Common;

namespace InvoiceHub.Domain.Interfaces.Infrastructure;

public interface IFileStorageService
{
    /// <summary>
    /// Uploads a file to blob storage
    /// </summary>
    Task<FileUploadResult> UploadAsync(
        Stream fileStream,
        string fileName,
        string containerName,
        string contentType,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads a file from blob storage
    /// </summary>
    Task<Stream> DownloadAsync(
        string filePath,
        string containerName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a file from blob storage
    /// </summary>
    Task<bool> DeleteAsync(
        string filePath,
        string containerName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the URL of a file
    /// </summary>
    string GetFileUrl(string filePath, string containerName, DateTime? expiry = null);

    /// <summary>
    /// Checks if a file exists
    /// </summary>
    Task<bool> FileExistsAsync(
        string filePath,
        string containerName,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Copies a file within blob storage
    /// </summary>
    Task<string> CopyAsync(
        string sourcePath,
        string destinationPath,
        string containerName,
        CancellationToken cancellationToken = default);
}