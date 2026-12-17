namespace InvoiceHub.Domain.Common;

public class FileUploadResult
{
    public bool Success { get; set; }
    public string BlobPath { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string ContentType { get; set; } = string.Empty;
    public string ErrorMessage { get; set; }

    public static FileUploadResult SuccessResult(string blobPath, string fileUrl, string fileName, long fileSize, string contentType)
    {
        return new FileUploadResult
        {
            Success = true,
            BlobPath = blobPath,
            FileUrl = fileUrl,
            FileName = fileName,
            FileSize = fileSize,
            ContentType = contentType
        };
    }

    public static FileUploadResult FailureResult(string errorMessage)
    {
        return new FileUploadResult
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}