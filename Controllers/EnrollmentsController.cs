using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS_Project.Models;
using SIMS_Project.Repositories;
using System.Threading.Tasks;
using System.Linq;

namespace SIMS_Project.Controllers
{
    [Authorize(Roles = "Student")] // Chỉ sinh viên mới được vào
    public class EnrollmentsController : Controller
    {
        private readonly IClassRepository _classRepo;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public EnrollmentsController(IClassRepository classRepo, IEnrollmentRepository enrollmentRepo)
        {
            _classRepo = classRepo;
            _enrollmentRepo = enrollmentRepo;
        }

        // 1. Xem danh sách các lớp ĐANG MỞ để đăng ký
        public async Task<IActionResult> Index()
        {
            // Lấy tất cả lớp
            var allClasses = await _classRepo.GetAllClassesAsync();

            // Chỉ lấy lớp có Status = Open
            var openClasses = allClasses.Where(c => c.Status == ClassStatus.Open);

            return View(openClasses);
        }

        // 2. Xử lý hành động Đăng ký (Enroll)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int classId)
        {
            // Lấy thông tin sinh viên đang đăng nhập
            var userEmail = User.Identity.Name;
            var studentId = await _enrollmentRepo.GetStudentIdByEmailAsync(userEmail);

            if (studentId == 0) return NotFound("Student account not found.");

            // Kiểm tra 1: Sinh viên đã đăng ký lớp này chưa?
            if (await _enrollmentRepo.IsStudentEnrolledInClassAsync(studentId, classId))
            {
                TempData["Error"] = "You are already enrolled in this class.";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra 2: Lớp đã đầy chưa?
            var classInfo = await _classRepo.GetClassByIdAsync(classId);
            var currentCount = await _enrollmentRepo.GetEnrollmentCountAsync(classId);

            if (classInfo == null) return NotFound("Class not found.");
            
            if (currentCount >= classInfo.MaxCapacity)
            {
                TempData["Error"] = "Class is full.";
                return RedirectToAction(nameof(Index));
            }

            // Mọi thứ OK -> Lưu đăng ký
            var enrollment = new Enrollment
            {
                ClassId = classId,
                StudentId = studentId,
                Grade = Grade.InProgress
            };

            await _enrollmentRepo.AddEnrollmentAsync(enrollment);

            TempData["Success"] = "Enrollment successful!";
            return RedirectToAction("MyProfile", "Students"); // Chuyển hướng về trang Profile
        }
    }
}