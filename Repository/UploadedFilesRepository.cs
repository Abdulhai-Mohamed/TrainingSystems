using Contraacts;
using Entities;
using Entities.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Repository
{
    public class UploadedFilesRepository : RepositoryBase<UploadedFiles>, IUploadedFilesRepository
    {
        public UploadedFilesRepository(RepositoryContext RepositoryContext) : base(RepositoryContext)
        {
        }

        //3-see Miscellaneous about Members of a class

        //CREATE
        public void PostFile(UploadedFiles UploadedFiles) =>
            Create(UploadedFiles);

        //READ
        public async Task<IEnumerable<UploadedFiles>> GetAllFilesAsync(bool trackChanges) =>
           await FindAll(trackChanges).OrderBy(UploadedFiles => UploadedFiles.FileName).ToListAsync();

        //note we here fixed and write the condition manually
        public async Task<UploadedFiles> GetUploadedFileByIdAsync(Guid UploadedFileId, bool trackChanges) =>
           await FindByConditionSingle(UploadedFiles => UploadedFiles.FileId.Equals(UploadedFileId), trackChanges).SingleOrDefaultAsync();

        //UPDATE

        //DELETE

        public IQueryable<UploadedFiles> IncludeFileEntities(params Expression<Func<UploadedFiles, object>>[] includes) =>
          IncludeRelatedEntities(includes);
    }
}