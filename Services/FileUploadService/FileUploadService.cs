using Contraacts;
using Entities.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.IdentityModel.Tokens.Jwt;

namespace Services.FileUplaod_Service
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment IWebHostEnvironment;
        private readonly UserManager<ApplicationUser> UserManager;
        private readonly IRepositoryManger IRepositoryManger;

        public FileUploadService(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager, IRepositoryManger iRepositoryManger)
        {
            IWebHostEnvironment = environment;
            UserManager = userManager;
            IRepositoryManger = iRepositoryManger;
        }

        public async Task<List<UploadedFiles>> AllUploadedFilesByAnyUser()
        {
            List<UploadedFiles> files = IRepositoryManger.UploadedFiles.IncludeFileEntities(f => f.Downloaders, f => f.Uploader).ToList();

            return files;
        }

        public async Task<FileModel<List<UploadedFiles>>> UploadedFilesByUser(string userEmail)
        {
            FileModel<List<UploadedFiles>> model = new();
            var user = await UserManager.Users.Include(u => u.UserUploadedFiles).FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user is null)
            {
                model.Message = "No user found by this Email";
                return model;
            }
            model.Data = user.UserUploadedFiles.ToList();
            return model;
        }

        public async Task<FileModel<List<UploadedFiles>>> DownloadedFilesByUser(string userEmail)
        {
            FileModel<List<UploadedFiles>> model = new();
            var user = await UserManager.Users.Include(u => u.UserDownloadedFiles).FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user is null)
            {
                model.Message = "No user found by this Email";
                return model;
            }
            model.Data = user.UserDownloadedFiles.ToList();
            return model;
        }

        public async Task<string> UploadFile(IList<IFormFile> Files, string FolderPath, string jwtToken)
        {
            if (IWebHostEnvironment.IsProduction()) return "Ops!!, Due to limted free hosting plane and size limitations, this service only avaliable for local try";

            if (Files.Count <= 0) return "No files provided";

            if (String.IsNullOrEmpty(jwtToken)) return "Invalid JWT Token";

            var handler = new JwtSecurityTokenHandler();
            var jwtSecurityToken = handler.ReadJwtToken(jwtToken);

            var LoggedinEmail = jwtSecurityToken.Claims.Single(t => t.Type == "UserEmailClaim").Value;
            var user = await UserManager.FindByEmailAsync(LoggedinEmail);
            if (user is null) return "No user found for this JWT";
            //1-where to save uploded items:
            string uploadsFolder = FolderPath;
            //the folowing is example of object from IFormFile which in our case is model.Photes[n]
            //for model.Photes[0]
            //Name     Value          Type
            //[0]	{Microsoft.AspNetCore.Http.FormFile}	Microsoft.AspNetCore.Http.IFormFile {Microsoft.AspNetCore.Http.FormFile}
            //ContentDisposition	"form-data; name=\"Photos\"; filename=\"Screenshot 2023-11-22 042825.png\""	string
            //ContentType	"image/png"	string
            //FileName	"Screenshot 2023-11-22 042825.png"	string
            //Headers	{Microsoft.AspNetCore.Http.HeaderDictionary}	Microsoft.AspNetCore.Http.IHeaderDictionary {Microsoft.AspNetCore.Http.HeaderDictionary}
            //Length	290691	long
            //Name	"Photos"	string

            //2-save fiels
            string uniqueFileName = null;//

            // Loop thru each selected file
            foreach (IFormFile file in Files)
            {
                //2-uniqueFileName:
                // To make sure the file name is unique we are appending a new
                // GUID value and and an underscore to the file name
                //TADA because of that line we create  a sperate view modell, cause in our DB
                //we want just the name of the photo, however in our server we want the file itself
                uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;//"e2779805-1801-4b02-9a56-4178d2b97b3a_2.jpg"

                //3-full path[folder +file]:
                string FullFilePath = Path.Combine(uploadsFolder, uniqueFileName);

                //4-create the content of the image to by copy it to our specific full file path:
                // Use CopyTo() method provided by IFormFile interface to
                // copy the file to wwwroot/images folder
                //create the file in the server
                using (var stream = new FileStream(FullFilePath, FileMode.Create))
                {
                    //note that this line is indeed the line who create the file, you just give it the path to create at then he crearte the file indeed
                    file.CopyTo(stream);
                }
                var megaByte = Math.Round((double)file.Length / (1024 * 1024), 3);
                //create the file in the db
                UploadedFiles newFile = new UploadedFiles()
                {
                    FileName = file.FileName,
                    StoredFileName = uniqueFileName,
                    ContentType = file.ContentType,
                    SizeInBytes = file.Length,
                    SizeInMegaBytes = megaByte,
                    FilePath = FullFilePath,
                    UploadDate = DateTime.UtcNow,
                    UploaderUserId = user.Id,
                    DownloadCount = 0,
                    Downloaders = new List<ApplicationUser>(),
                    LastDownloadedOn = DateTime.MinValue,
                };
                IRepositoryManger.UploadedFiles.PostFile(newFile);
                //user.UserUploadedFiles.Add(newFile);
                await IRepositoryManger.SaveAsync();
                await UserManager.UpdateAsync(user);//we update user
                                                    // newFile.Downloaders.Clear();
            }
            var user2 = await UserManager.FindByEmailAsync(LoggedinEmail);
            // newFile.Downloaders.Clear();
            return String.Empty;
        }

        public async Task<FileModel<UploadedFiles>> DownloadFile(string userId, Guid fileId)
        {
            FileModel<UploadedFiles> model = new();

            var user = await UserManager.FindByIdAsync(userId);
            if (user is null)
            {
                model.Message = "No user found by this Id";
                return model;
            }
            UploadedFiles file = IRepositoryManger.UploadedFiles.IncludeFileEntities(f => f.Downloaders, f => f.Uploader).Where(f => f.FileId == fileId).SingleOrDefault();
            //we trach change because we don't want manually call dbcontext.update()

            //If you're wondering why you don't explicitly see a call to an update method of the
            //DbContext(SaveChanges or similar), it's because the changes are likely being tracked by the DbContext's
            //change tracker.When you modify an entity that is being tracked by the DbContext, the changes are detected
            //automatically when calling SaveChanges. This is part of Entity Framework's change tracking mechanism.
            ////
            //so you maybe ask when it tracked? inside ValidateEmployeeForCompanyExistsAttribute we get the entity and tracked it
            //we track it in each put/patch method

            if (file == null)
            {
                model.Message = "No File Founded by this Id";
                return model;
            }
            ////
            //also note that same in amny to many, when one list populated ,the others populated two
            //this mean when you add file to downloaedFiles list of the user, the list of DownloadersUsers of the file will populated by the user too

            if (!file.Downloaders.Contains(user))
            {
                file.DownloadCount += 1;
                file.LastDownloadedOn = DateTime.UtcNow;
                file.Downloaders.Add(user);
            }
            //user.UserDownloadedFiles.Add(newFile);
            await IRepositoryManger.SaveAsync();

            //note here we save directly bc entity is already tracked

            model.Data = file;
            return model;
        }
    }
}