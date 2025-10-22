using Contraacts;
using Entities;
using Entities.Models;

namespace Repository
{
    public class UpdateInfoRepository : RepositoryBase<UpdateInfo>, IUpdateInfoRepository
    {
        public UpdateInfoRepository(RepositoryContext RepositoryContext) : base(RepositoryContext)
        {
        }

        //DELETE
        public void DeleteUpdateInfoRange(string userId) =>
            DeleteRange(UpdateInfo => UpdateInfo.ApplicationUserId.Equals(userId));
    }
}