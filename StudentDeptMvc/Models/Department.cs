using System.ComponentModel.DataAnnotations;

namespace StudentDeptMvc.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
