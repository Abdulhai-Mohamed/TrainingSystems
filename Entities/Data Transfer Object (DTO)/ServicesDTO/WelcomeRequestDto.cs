using System.ComponentModel.DataAnnotations;

namespace Entities.Data_Transfer_Object__DTO_.ServicesDTO
{
    public class WelcomeRequestDto
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Email { get; set; }
    }
}
