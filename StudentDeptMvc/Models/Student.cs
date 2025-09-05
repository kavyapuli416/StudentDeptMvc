using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentDeptMvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }

        [EmailAddress, StringLength(200)]
        public string? Email { get; set; }

        [Display(Name = "Department")]
        public int DepartmentId { get; set; }

        // Navigation
        public Department? Department { get; set; }
    }
}
