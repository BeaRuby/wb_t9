using System.Collections.Generic;
using UniversityStudentManagement.Models;

namespace UniversityStudentManagement.ViewModels
{
    // ViewModel for complex filtering: Combine search criteria and results
    public class StudentFilterViewModel
    {
        // Search criteria
        public string SearchName { get; set; } // Search by student name
        public string SearchAddress { get; set; } // Search by address
        public int? SelectedCampusId { get; set; } // Filter by campus

        // Dropdown options: All campuses
        public List<UniversityCampus> CampusList { get; set; }

        // Filter results: Matched students
        public List<Student> FilteredStudents { get; set; }
    }
}