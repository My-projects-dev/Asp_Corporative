namespace Asp_Corporative.Services
{
    public interface IFileService
    {
        Task<string> UploadFileAsync(IFormFile file, string folderPath);
        Task<string> UpdateFileAsync(IFormFile file, string folderPath, string oldPhoto);
        bool DeleteFile(string filePath);
    }
}
