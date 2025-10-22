using Entities.Models;
using Microsoft.AspNetCore.Http;

namespace Contraacts
{
    public interface IFileUploadService
    {
        Task<FileModel<List<UploadedFiles>>> UploadedFilesByUser(string userEmail);

        Task<FileModel<List<UploadedFiles>>> DownloadedFilesByUser(string userEmail);

        Task<List<UploadedFiles>> AllUploadedFilesByAnyUser();

        Task<string> UploadFile(IList<IFormFile> Files, string FolderPath, string jwtToken);

        Task<FileModel<UploadedFiles>> DownloadFile(string userId, Guid fileId);
    }
}