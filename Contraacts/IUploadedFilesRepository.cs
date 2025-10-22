using Entities.Models;
using System.Linq.Expressions;

namespace Contraacts
{
    public interface IUploadedFilesRepository
    {
        void PostFile(UploadedFiles UploadedFiles);

        Task<IEnumerable<UploadedFiles>> GetAllFilesAsync(bool trackChanges);

        Task<UploadedFiles> GetUploadedFileByIdAsync(Guid UploadedFileId, bool trackChanges);

        IQueryable<UploadedFiles> IncludeFileEntities(params Expression<Func<UploadedFiles, object>>[] includes);
    }
}