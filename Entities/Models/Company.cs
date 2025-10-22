using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities.Models
{
    public class Company
    {
        [Column("ComapnyId")]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Company name is required field")]
        [MaxLength(70, ErrorMessage = "Maximum length for the name is 70 character")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Company adress is required field")]
        [MaxLength(60, ErrorMessage = "Maximum length for the adress is 60 character")]
        public string Address { get; set; }

        public string Country { get; set; }
        public bool IsActive { get; set; }
        public bool IsFANG { get; set; }
        public int ProfitsPerYear { get; set; }

        public IEnumerable<Employee> Employees { get; set; }

        public Company()
        {
            // Initialize the Employees list in the constructor
            Employees = new List<Employee>();
        }
    }
}