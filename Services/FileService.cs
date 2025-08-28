namespace Asp_Corporative.Services
{
    public class FileService : IFileService
    {
        public async Task<string> UploadFileAsync(IFormFile file, string folderPath)
        {
            if (file == null)
                return null;

            var extension = Path.GetExtension(file.FileName);
            string newName = Guid.NewGuid().ToString() + extension;
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderPath, newName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return newName;
        }

        public async Task<string> UpdateFileAsync(IFormFile file, string folderPath, string? oldPhoto)
        {
            string uploadedFileName = await UploadFileAsync(file, folderPath);

            if (!string.IsNullOrEmpty(oldPhoto))
            {
                string oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderPath, oldPhoto);
                DeleteFile(oldImagePath);
            }

            return uploadedFileName;
        }

        public bool DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                return true;
            }
            return false;
        }
    }
}
