using System.ComponentModel.DataAnnotations;

namespace Entities.Data_Transfer_Object__DTO_.AuthenticationDTO
{
    public class PostLoginUserDTO
    {
        [Required(ErrorMessage = "Email is required field")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required field")]
        public string Password { get; set; }
    }
}