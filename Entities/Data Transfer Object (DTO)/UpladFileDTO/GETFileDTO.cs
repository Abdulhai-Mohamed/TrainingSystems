using Entities.Data_Transfer_Object__DTO_.SecurityManagerDTO.AuthenticationDTO;

namespace Entities.Data_Transfer_Object__DTO_.UpladFileDTO
{
    public class GETFileDTO
    {
        public Guid FileId { get; set; } // Primary key

        public string FileName { get; set; } // Original file name
        public string ContentType { get; set; } // MIME type of the file
        public long SizeInBytes { get; set; }
        public double SizeInMegaBytes { get; set; }
        public DateTime UploadDate { get; set; } // Date and time when the file was uploaded
        public DateTime LastDownloadedOn { get; set; } // Date and time when the file was last downloaded
        public int DownloadCount { get; set; } // Number of times the file has been downloaded

        public string UploaderUserId { get; set; } // Date and time when the file was uploaded

        public List<GETUser> Downloaders { get; set; }

        public GETFileDTO()
        {
            Downloaders = new List<GETUser>();
        }
    }
}