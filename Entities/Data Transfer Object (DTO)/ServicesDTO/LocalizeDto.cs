using System.ComponentModel.DataAnnotations;

namespace Entities.Data_Transfer_Object__DTO_.ServicesDTO
{
    public class LocalizeDto
    {
        [Required(ErrorMessage = "required")]
        public string Name { get; set; }
    }
}
