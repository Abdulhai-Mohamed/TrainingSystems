using Contraacts;
using Entities;

namespace Repository
{
    //RepositoryManger contain all  repositorries as properties, also we inject them by DI

    public class RepositoryManger : IRepositoryManger
    {
        private readonly RepositoryContext _RepositoryContext;
        private ICompanyRepository CompanyRepository;
        private IEmployeeRepository EmployeeRepository;
        private IUpdateInfoRepository UpdateInfoRepository;
        private IRefreshTokenRepository RefreshTokenRepository;
        private IUploadedFilesRepository UploadedFilesRepository;

        public RepositoryManger(RepositoryContext RepositoryContext, ICompanyRepository _CompanyRepository, IEmployeeRepository _EmployeeRepository, IUpdateInfoRepository updateInfoRepository, IRefreshTokenRepository iRefreshTokenRepository, IUploadedFilesRepository uploadedFilesRepository)
        {
            _RepositoryContext = RepositoryContext;
            CompanyRepository = _CompanyRepository;
            EmployeeRepository = _EmployeeRepository;
            UpdateInfoRepository = updateInfoRepository;
            RefreshTokenRepository = iRefreshTokenRepository;
            UploadedFilesRepository = uploadedFilesRepository;
        }

        //instaed of manually(by new) create instance of CompanyRepository  to represent ICompanyRepository=>
        //i registerd CompanyRepository as ICompanyRepository  service
        public ICompanyRepository Company
        {
            get
            {
                //if (CompanyRepository == null)
                //{
                //    CompanyRepository = new CompanyRepository(_RepositoryContext);
                //}
                return CompanyRepository;
            }
        }

        public IEmployeeRepository Employee
        {
            get
            {
                //if (EmployeeRepository == null)
                //{
                //    EmployeeRepository = new EmployeeRepository(_RepositoryContext);
                //}
                return EmployeeRepository;
            }
        }

        public IUpdateInfoRepository UpdateInfo
        {
            get
            {
                //if (EmployeeRepository == null)
                //{
                //    EmployeeRepository = new EmployeeRepository(_RepositoryContext);
                //}
                return UpdateInfoRepository;
            }
        }

        public IRefreshTokenRepository RefreshToken
        {
            get
            {
                //if (EmployeeRepository == null)
                //{
                //    EmployeeRepository = new EmployeeRepository(_RepositoryContext);
                //}
                return RefreshTokenRepository;
            }
        }

        public IUploadedFilesRepository UploadedFiles
        {
            get
            {
                //if (EmployeeRepository == null)
                //{
                //    EmployeeRepository = new EmployeeRepository(_RepositoryContext);
                //}
                return UploadedFilesRepository;
            }
        }

        public async Task SaveAsync() =>
          await _RepositoryContext.SaveChangesAsync();
    }
}