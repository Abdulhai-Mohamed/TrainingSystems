using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    //scince one user can upload many files and one file can downloaded by many users
    //we have o implment many to many realtionship between user and file 
    public class UpdateInfo
    {
        [Column("Update Info Id")]
        [Key]
        public Guid UpdateInfoId { get; set; }

        // although that ef create the FK automatically in the db table we will create it manually because we need to use in the code
        [ForeignKey("ApplicationUserId")]
        public string ApplicationUserId { get; set; }

        public DateTime CreatedOn { get; set; }

        [Column("New User Name")]
        public string NewUserName { get; set; }

        public string NewEmail { get; set; }

        [Column("New Phone Number")]
        public string NewPhoneNumber { get; set; }

        [Column("Current Password")]
        public string CurrentPassword { get; set; }

        [Column("New Password")]
        public string NewPassword { get; set; }
    }
}