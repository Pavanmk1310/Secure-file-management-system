namespace FileUploadApi.Services
{
    public class FileService
    {
        public string SaveFile(string userId, IFormFile file, string? customName = null)
        {
            var fileName = string.IsNullOrEmpty(customName) ? file.FileName : customName;

            var userFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", userId);

            if (!Directory.Exists(userFolder))
                Directory.CreateDirectory(userFolder);

            var filePath = Path.Combine(userFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            file.CopyTo(stream);

            return filePath;
        }

        public bool DeleteFile(string userId, string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", userId, fileName);

            if (!File.Exists(filePath))
                return false;

            File.Delete(filePath);
            return true;
        }

        public string[] GetUserFiles(string userId)
        {
            var userFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", userId);

            if (!Directory.Exists(userFolder))
                return Array.Empty<string>();

            return Directory.GetFiles(userFolder).Select(Path.GetFileName).ToArray();
        }
    }
}
