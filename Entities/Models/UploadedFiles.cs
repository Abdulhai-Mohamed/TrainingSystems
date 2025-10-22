using System.ComponentModel.DataAnnotations;

namespace Entities.Models
{
    //we want allowing one person to upload many files and one file to be downloaded by many persons
    //this mean many to many realtionship, so we have list of other entity in eact one
    //also note that although the tabels genereated automatically you may need to explicitly add the entits inside Dbset<> to be able use it on code on the crud operations
    public class UploadedFiles
    {
        [Key]
        public Guid FileId { get; set; } // Primary key

        public string FileName { get; set; } // Original file name
        public string StoredFileName { get; set; }
        public string ContentType { get; set; } // MIME type of the file
        public long SizeInBytes { get; set; }
        public double SizeInMegaBytes { get; set; }
        public string FilePath { get; set; } // Path or URL to the stored file
        public DateTime UploadDate { get; set; } // Date and time when the file was uploaded
        public int DownloadCount { get; set; } // Number of times the file has been downloaded
        public DateTime LastDownloadedOn { get; set; } // Date and time when the file was last downloaded

        //scince we want one user can upload many files and one file can be downloaded by many users
        //we want 1toMay from user to file for uploads, and Many to Many for user to file downloads
        //Establishes the One-to-Many relationship between User and File for uploaded files.
        //Sets up the Many-to-One relationship between File and User for the uploader.
        //Defines a Many-to-Many relationship between User and File for downloaded files using a join table named "FileDownloads."
        //we apply this by fluent api for the user and UploadedFiles configuration
        ////
        //also note that in the 1 to many reation in uploading, the file uis added to the list directly after craete the file
        //so you dont need to add it again because he already added because when create file you set to the user id as the uploaderID
        ////
        //also note that same in amny to many, when one list populated ,the others populated two
        //this mean when you add file to downloaedFiles list of the user, the list of DownloadersUsers of the file will populated by the user too
        public string UploaderUserId { get; set; } // Date and time when the file was uploaded

        public ApplicationUser Uploader { get; set; }
        public List<ApplicationUser> Downloaders { get; set; }

        public UploadedFiles()
        {
            Downloaders = new List<ApplicationUser>();
        }
    }
}