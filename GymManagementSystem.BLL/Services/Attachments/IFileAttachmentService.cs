using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystem.BLL.Services.GymManagementAttachments
{
    public interface IFileAttachmentService
    {
        public Task<string?> UploadFile(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);
        public bool DeleteFile(string fileName, string folderName, CancellationToken ct = default);
        public (Stream fileStream, string fileContentType)? GetFile(string folderName, string fileName);
    }
}
