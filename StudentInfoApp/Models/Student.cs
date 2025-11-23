using System.ComponentModel.DataAnnotations;

namespace StudentInfoApp.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Student Name is required")]
        [StringLength(50, ErrorMessage = "Name cannot exceed 50 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Course is required")]
        [StringLength(50, ErrorMessage = "Course name cannot exceed 50 characters")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Semester is required")]
        [Range(1, 12, ErrorMessage = "Semester must be between 1 and 12")]
        public int Semester { get; set; }
    }
}