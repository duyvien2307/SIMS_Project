using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SIMS_Project.Models;
using SIMS_Project.Patterns;
using SIMS_Project.Repositories;
using SIMS_Project.Services;
using SIMS_Project.ViewModels;
using SIMS_Project.Helpers;
using System.IO;
using System.Threading.Tasks;
using System.Linq;

namespace SIMS_Project.Controllers
{
    [Authorize]
    public class TeachersController : Controller
    {
        private readonly ITeacherRepository _teacherRepo;
        private readonly IClassRepository _classRepo;
        private readonly ILoggerService _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public TeachersController(ITeacherRepository teacherRepo,
                                  IClassRepository classRepo,
                                  ILoggerService logger,
                                  UserManager<IdentityUser> userManager,
                                  IEnrollmentRepository enrollmentRepo)
        {
            _teacherRepo = teacherRepo;
            _classRepo = classRepo;
            _logger = logger;
            _userManager = userManager;
            _enrollmentRepo = enrollmentRepo;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(int? pageNumber)
        {
            var allTeachers = await _teacherRepo.GetAllTeachersAsync();
            int pageSize = 10;
            return View(PaginatedList<Teacher>.Create(allTeachers, pageNumber ?? 1, pageSize));
        }

        // ... (Giữ nguyên Details) ...
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var teacher = await _teacherRepo.GetTeacherByIdAsync(id.Value);
            return teacher == null ? NotFound() : View(teacher);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // --- CẬP NHẬT HÀM CREATE: Nhận Password từ Form ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,FullName,TeacherCode,Email")] Teacher teacher, string Password)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra đuôi email (nếu cần)
                if (!teacher.Email.Trim().EndsWith("@edu.com"))
                {
                    ModelState.AddModelError("Email", "Teacher email must end with @edu.com");
                    return View(teacher);
                }

                if (string.IsNullOrEmpty(Password))
                {
                    ModelState.AddModelError("", "Password is required.");
                    return View(teacher);
                }
                var user = new IdentityUser { UserName = teacher.Email, Email = teacher.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Teacher");
                    await _teacherRepo.AddTeacherAsync(teacher);
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(teacher);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var teacher = await _teacherRepo.GetTeacherByIdAsync(id.Value);
            return teacher == null ? NotFound() : View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Teacher teacher)
        {
            if (id != teacher.Id) return NotFound();
            if (ModelState.IsValid)
            {
                await _teacherRepo.UpdateTeacherAsync(teacher);
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var teacher = await _teacherRepo.GetTeacherByIdAsync(id.Value);
            return teacher == null ? NotFound() : View(teacher);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _teacherRepo.GetTeacherByIdAsync(id);
            if (teacher != null)
            {
                await _teacherRepo.DeleteTeacherAsync(id);
                _logger.Log($"Admin deleted teacher: {teacher.FullName}");
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult ImportCSV() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ImportCSV(UploadFileViewModel model)
        {
            if (model.File == null || model.File.Length == 0)
            {
                ModelState.AddModelError("File", "Please select a file.");
                return View(model);
            }
            try
            {
                using (var reader = new StreamReader(model.File.OpenReadStream()))
                {
                    await reader.ReadLineAsync();
                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        var parts = line.Split(',');
                        if (parts.Length < 4) continue;

                        var fullName = parts[0].Trim();
                        var teacherCode = parts[1].Trim();
                        var email = parts[2].Trim();
                        var password = parts[3].Trim();

                        if (!email.EndsWith("@edu.com")) continue;

                        var existingUser = await _userManager.FindByEmailAsync(email);
                        if (existingUser == null)
                        {
                            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                            var result = await _userManager.CreateAsync(user, password);
                            if (result.Succeeded) await _userManager.AddToRoleAsync(user, "Teacher");
                            else continue;
                        }
                        if (!_teacherRepo.TeacherExistsByEmail(email))
                        {
                            var teacher = new Teacher { FullName = fullName, TeacherCode = teacherCode, Email = email };
                            await _teacherRepo.AddTeacherAsync(teacher);
                        }
                    }
                }
                TempData["SuccessMessage"] = "Import successful!";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(model);
            }
        }

        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> MyClasses()
        {
            var userEmail = User.Identity.Name;
            var allTeachers = await _teacherRepo.GetAllTeachersAsync();
            var currentTeacher = allTeachers.FirstOrDefault(t => t.Email == userEmail);

            if (currentTeacher == null) return NotFound("Teacher profile not found.");

            var myClasses = await _classRepo.GetClassesByTeacherIdAsync(currentTeacher.Id);
            return View(myClasses);
        }

        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> ClassDetails(int id)
        {
            var userEmail = User.Identity.Name;
            var classInfo = await _classRepo.GetClassByIdAsync(id);
            if (classInfo == null) return NotFound();
            if (classInfo.Teacher.Email != userEmail) return Forbid();

            var enrollments = await _enrollmentRepo.GetEnrollmentsByClassAsync(id);
            ViewData["ClassName"] = classInfo.ClassName;
            return View(enrollments);
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGrade(int enrollmentId, Grade? grade)
        {
            var enrollment = await _enrollmentRepo.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null) return NotFound();

            if (enrollment.IsLocked)
            {
                TempData["Error"] = "Grade is locked.";
                return RedirectToAction(nameof(ClassDetails), new { id = enrollment.ClassId });
            }

            enrollment.Grade = grade;
            await _enrollmentRepo.UpdateEnrollmentAsync(enrollment);

            TempData["Success"] = "Grade saved!";
            return RedirectToAction(nameof(ClassDetails), new { id = enrollment.ClassId });
        }

        [HttpPost]
        [Authorize(Roles = "Teacher")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LockGrade(int enrollmentId)
        {
            var enrollment = await _enrollmentRepo.GetEnrollmentByIdAsync(enrollmentId);
            if (enrollment == null) return NotFound();

            if (enrollment.Grade == Grade.InProgress)
            {
                TempData["Error"] = "Grade is in progress!";
                return RedirectToAction(nameof(ClassDetails), new { id = enrollment.ClassId });
            }

            enrollment.IsLocked = true;
            await _enrollmentRepo.UpdateEnrollmentAsync(enrollment);

            TempData["Success"] = "Grade finalized!";
            return RedirectToAction(nameof(ClassDetails), new { id = enrollment.ClassId });
        }
    }
}