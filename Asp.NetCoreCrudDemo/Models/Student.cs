using System.ComponentModel.DataAnnotations;

namespace Asp.NetCoreCrudDemo.Models
{
    public class Student
    {
        [Key]
        [Display(Name="Student Id")]
        public int StudentId { get; set; }
        [Required]
        [Display(Name="Student Name")]
        public string Name { get; set; }
        public string Email { get; set; }
        public string Courses { get; set; }
        [Display(Name="Enrollment Date")]
        public DateTime EnrollmentDate{get; set;}
    }
}
