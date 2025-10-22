using Microsoft.AspNetCore.Identity;

namespace Entities.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string NewPasswordReset { get; set; }
        public string _2FACode { get; set; }
        public DateTime _2FACodeCreatedAt { get; set; }

        public List<RefreshToken> RefreshTokens { get; set; }
        public ICollection<UpdateInfo> UpdateInfos { get; set; }

        //scince we want one user can upload many files and one file can be downloaded by many users
        //we want 1toMay from user to file for uploads, and Many to Many for user to file downloads
        //Establishes the One-to-Many relationship between User and File for uploaded files.
        //Sets up the Many-to-One relationship between File and User for the uploader.
        //Defines a Many-to-Many relationship between User and File for downloaded files using a join table named "FileDownloads."
        //we apply this by fluent api for the user and UploadedFiles configuration
        //also note that in the 1 to many reation in uploading, the file uis added to the list directly after craete the file
        //so you dont need to add it again because he already added because when create file you set to the user id as the uploaderID
        ////
        //also note that same in amny to many, when one list populated ,the others populated two
        //this mean when you add file to downloaedFiles list of the user, the list of DownloadersUsers of the file will populated by the user too
        public List<UploadedFiles> UserUploadedFiles { get; set; }

        public List<UploadedFiles> UserDownloadedFiles { get; set; }

        public ApplicationUser()
        {
            // Initialize the RefreshTokens list in the constructor
            RefreshTokens = new List<RefreshToken>();
            UpdateInfos = new List<UpdateInfo>();
            UserUploadedFiles = new List<UploadedFiles>();
            UserDownloadedFiles = new List<UploadedFiles>();
        }
    }
}