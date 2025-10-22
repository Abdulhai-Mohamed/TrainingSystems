using System.ComponentModel.DataAnnotations;

namespace Entities.Data_Transfer_Object__DTO_.AuthenticationDTO
{
    public class PostResetPassowrdDTO
    {
        [Required(ErrorMessage = "Email is required field")]
        public string Email { get; set; }

        [Required(ErrorMessage = "New Password is required field")]
        public string NewPassword { get; set; }
    }
}