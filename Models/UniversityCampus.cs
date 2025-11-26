using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityStudentManagement.Models
{
    public class UniversityCampus
    {
        // Unique ID for campus
        public int Id { get; set; }

        [Required(ErrorMessage = "Campus name is required")]
        [Display(Name = "Campus Name")]
        public string Name { get; set; }

        // One-to-many relationship: One campus has multiple students
        public List<Student> Students { get; set; } = new List<Student>();
    }
}