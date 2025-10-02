using System.ComponentModel.DataAnnotations;

namespace Student_Management_System.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
     
        public string FullName { get; set; }

        public string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Password { get; set; }

        public DateTime DateOfBirth { get; set; }
    
        public bool IsGraduated { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();


    }
}
