using Student_Management_System.Models;

namespace Student_Management_System.ViewModel
{
    public class DashboardViewModel
    {

        public int TotalStudents { get; set; }
        public int GraduatedStudents { get; set; }
        public int ActiveStudents { get; set; }

        public List<Enrollment> RecentEnrollments { get; set; }
    }
}




