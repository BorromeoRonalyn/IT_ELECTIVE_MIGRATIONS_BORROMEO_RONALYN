using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var data = await _context.Subjects
                .Include(s => s.Course)
                .ThenInclude(c => c.Students)
                .Select(s => new CourseStudentViewModel
                {
                    Name = s.SubjectName,
                    StudentName = s.Course.Students.FirstOrDefault().StudentName,
                    CourseName = s.Course.CourseName,
                    NumberOfSubjects = s.Course.Subjects.Count()
                })
                .ToListAsync();

            return View(data);
        }
    }
}