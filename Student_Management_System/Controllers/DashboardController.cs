using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Data;
using Student_Management_System.ViewModel;

namespace Student_Management_System.Controllers
{
    public class DashboardController : Controller
    {

    
        private readonly AppDBContext _context;

        public DashboardController(AppDBContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var viewmodel = new DashboardViewModel
            {
                TotalStudents = _context.Students.Count(),
                GraduatedStudents = _context.Students.Count(s => s.IsGraduated),
                ActiveStudents = _context.Students.Count(s => !s.IsGraduated),
                RecentEnrollments = _context.Enrollments
                                            .OrderByDescending(e => e.Id)
                                            .Take(10)
                                            .ToList()
            };

            return View(viewmodel);
        }
    }

}
