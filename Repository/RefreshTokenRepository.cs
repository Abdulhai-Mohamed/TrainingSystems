using Contraacts;
using Entities;
using Entities.Models;

namespace Repository
{
    public class RefreshTokenRepository : RepositoryBase<RefreshToken>, IRefreshTokenRepository
    {
        public RefreshTokenRepository(RepositoryContext RepositoryContext) : base(RepositoryContext)
        {
        }

        //DELETE
        public void DeleteUpdateInfoRange(string userId) =>
            DeleteRange(RefreshToken => RefreshToken.ApplicationUserId.Equals(userId));
    }
}