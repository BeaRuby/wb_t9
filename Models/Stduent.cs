using System.ComponentModel.DataAnnotations;

namespace UniversityStudentManagement.Models
{
    public class Student
    {
        // Unique ID for student
        public int Id { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [Display(Name = "Student Name")]
        public string Name { get; set; }

        [Display(Name = "Home Address")]
        public string Address { get; set; }

        // Associate with campus (logical foreign key)
        [Required(ErrorMessage = "Please select campus")]
        [Display(Name = "Campus")]
        public int CampusId { get; set; }

        // Navigation property: Link to campus
        public UniversityCampus Campus { get; set; }
    }
}