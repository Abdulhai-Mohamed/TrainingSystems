namespace Contraacts
{
    public interface IRefreshTokenRepository
    {
        //DELETE
        void DeleteUpdateInfoRange(string userId);
    }
}