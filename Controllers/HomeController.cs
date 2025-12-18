using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS_Project.Data;
using SIMS_Project.Models;
using SIMS_Project.Repositories;
using SIMS_Project.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace SIMS_Project.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly SIMS_ProjectContext _context;
        private readonly IEnrollmentRepository _enrollmentRepo;
        // Inject thêm 2 cái này để lấy dữ liệu cho Teacher
        private readonly ITeacherRepository _teacherRepo;
        private readonly IClassRepository _classRepo;

        public HomeController(SIMS_ProjectContext context,
                              IEnrollmentRepository enrollmentRepo,
                              ITeacherRepository teacherRepo,
                              IClassRepository classRepo)
        {
            _context = context;
            _enrollmentRepo = enrollmentRepo;
            _teacherRepo = teacherRepo;
            _classRepo = classRepo;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            if (User.IsInRole("Admin"))
            {
                // Admin Stats
                model.TotalStudents = _context.Students.Count();
                model.TotalTeachers = _context.Teachers.Count();
                model.TotalCourses = _context.Courses.Count();
                model.TotalClasses = _context.Classes.Count();
                model.OpenClasses = _context.Classes.Count(c => c.Status == ClassStatus.Open);
            }
            else if (User.IsInRole("Student"))
            {
                // Student Stats
                var userEmail = User.Identity.Name;
                var studentId = await _enrollmentRepo.GetStudentIdByEmailAsync(userEmail);

                if (studentId > 0)
                {
                    var myEnrollments = await _enrollmentRepo.GetEnrollmentsByStudentAsync(studentId);
                    model.StudentRegistered = myEnrollments.Count();
                    model.StudentCompleted = myEnrollments.Count(e => e.Grade != Grade.InProgress);
                }
            }
            else if (User.IsInRole("Teacher"))
            {
                // Teacher Stats (Logic mới)
                var userEmail = User.Identity.Name;

                // 1. Tìm Giáo viên
                var allTeachers = await _teacherRepo.GetAllTeachersAsync();
                var teacher = allTeachers.FirstOrDefault(t => t.Email == userEmail);

                if (teacher != null)
                {
                    // 2. Lấy danh sách lớp dạy
                    var myClasses = await _classRepo.GetClassesByTeacherIdAsync(teacher.Id);
                    model.TeacherClasses = myClasses.Count();

                    // 3. Tính tổng sinh viên và số bài chưa chấm
                    int totalStudents = 0;
                    int pendingGrades = 0;

                    foreach (var c in myClasses)
                    {
                        var enrollments = await _enrollmentRepo.GetEnrollmentsByClassAsync(c.Id);
                        totalStudents += enrollments.Count();
                        pendingGrades += enrollments.Count(e => e.Grade == Grade.InProgress);
                    }

                    model.TeacherStudents = totalStudents;
                    model.TeacherPendingGrades = pendingGrades;
                }
            }

            return View(model);
        }
    }
}