using GymManagementSystem.BLL.Services.GymManagementAttachments;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.Attachments
{
    public class FileAttachmentService : IFileAttachmentService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger _logger;
        public FileAttachmentService(IWebHostEnvironment webHostEnvironment, ILogger logger)
        {
            _env = webHostEnvironment;
            _logger = logger;
        }
        private const int _MAX_FILE_SIZE_BYTES = 5 * 1024 * 1024;
        private readonly string[] _Allowed_extentions = [".jpg", ".jpeg", ".png"];
        public async Task<string?> UploadFile(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            // Check the file and the data
            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length > _MAX_FILE_SIZE_BYTES || fileStream.Length == 0) return null;

            var extention = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(extention) || !_Allowed_extentions.Contains(extention)) return null;

            // get full path for the file
            var finalFolderPath = Path.Combine(_env.ContentRootPath, folderName);

            // Create directory if needed
            Directory.CreateDirectory(finalFolderPath);

            // getting unique file name
            var finalFileName = $"{Guid.NewGuid()}{fileName}";

            // final filePath
            var finalFilePath = Path.Combine(finalFolderPath, finalFileName);

            try
            {
                using var fs = new FileStream(finalFilePath, FileMode.Create, FileAccess.Write);
                await fileStream.CopyToAsync(fs, ct);
                _logger.LogInformation("File Created");
                return finalFilePath;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return null;
            }
        }
        public bool DeleteFile(string fileName, string folderName, CancellationToken ct)
        {
            var filePath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(filePath)) return false;

            try
            {
                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return false;
            }
        }

        public (Stream fileStream, string fileContentType)? GetFile(string folderName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(fileName)) return null;
            var filePath = Path.Combine(_env.ContentRootPath, folderName, fileName);
            if (!File.Exists(filePath)) return null;

            var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            var fileExtention = Path.GetExtension(fileName).ToLower();
            var contentType = fileExtention switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                _ => "application/octet-stream"
            };

            return (fs, contentType);
        }
    }
}
