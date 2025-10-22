namespace Contraacts
{
    public interface IRepositoryManger
    {
        ICompanyRepository Company { get; }
        IEmployeeRepository Employee { get; }
        IUpdateInfoRepository UpdateInfo { get; }
        IRefreshTokenRepository RefreshToken { get; }
        IUploadedFilesRepository UploadedFiles { get; }

        Task SaveAsync();
    }
}