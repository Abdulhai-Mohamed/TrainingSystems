using System.ComponentModel.DataAnnotations;

namespace Entities.Data_Transfer_Object__DTO_.AuthenticationDTO
{
    public class PostRegisterationUserDTO
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Required(ErrorMessage = "User Name required field")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required field")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Email is required field")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone Number is required field")]
        public string PhoneNumber { get; set; }

        public bool Enable2FA { get; set; }
    }
}