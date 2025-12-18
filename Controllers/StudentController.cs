using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIMS_Project.Models;
using SIMS_Project.Patterns;
using SIMS_Project.Repositories;
using SIMS_Project.Services;
using SIMS_Project.ViewModels;
using SIMS_Project.Helpers;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace SIMS_Project.Controllers
{
    [Authorize]
    public class StudentsController : Controller
    {
        private readonly IStudentRepository _repo;
        private readonly ILoggerService _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEnrollmentRepository _enrollmentRepo;

        public StudentsController(IStudentRepository repo,
                                  ILoggerService logger,
                                  UserManager<IdentityUser> userManager,
                                  IEnrollmentRepository enrollmentRepo)
        {
            _repo = repo;
            _logger = logger;
            _userManager = userManager;
            _enrollmentRepo = enrollmentRepo;
        }

        
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(int? pageNumber)
        {
            
            var allStudents = await _repo.GetAllStudentsAsync();

            
            int pageSize = 10;

            
            return View(PaginatedList<Student>.Create(allStudents, pageNumber ?? 1, pageSize));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var student = await _repo.GetStudentByIdAsync(id.Value);
            return student == null ? NotFound() : View(student);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,FullName,Email,StudentCode")] Student student, string Password)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrEmpty(Password))
                {
                    ModelState.AddModelError("", "Password is required.");
                    return View(student);
                }

                var user = new IdentityUser { UserName = student.Email, Email = student.Email, EmailConfirmed = true };
                var result = await _userManager.CreateAsync(user, Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Student");
                    await _repo.AddStudentAsync(student);
                    return RedirectToAction(nameof(Index));
                }
                foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(student);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var student = await _repo.GetStudentByIdAsync(id.Value);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,StudentCode")] Student student)
        {
            if (id != student.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    await _repo.UpdateStudentAsync(student);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_repo.StudentExists(student.Id)) return NotFound();
                    else throw;
                }
            }
            return View(student);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var student = await _repo.GetStudentByIdAsync(id.Value);
            return student == null ? NotFound() : View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _repo.GetStudentByIdAsync(id);
            if (student != null)
            {
                await _repo.DeleteStudentAsync(id);
                _logger.Log($"Admin deleted student: {student.FullName}");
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
                        var studentCode = parts[1].Trim();
                        var email = parts[2].Trim();
                        var password = parts[3].Trim();

                        var existingUser = await _userManager.FindByEmailAsync(email);
                        if (existingUser == null)
                        {
                            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                            var result = await _userManager.CreateAsync(user, password);
                            if (result.Succeeded) await _userManager.AddToRoleAsync(user, "Student");
                            else continue;
                        }
                        if (!_repo.StudentExistsByEmail(email))
                        {
                            var student = new Student { FullName = fullName, StudentCode = studentCode, Email = email };
                            await _repo.AddStudentAsync(student);
                        }
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(model);
            }
        }

        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyProfile()
        {
            var userEmail = User.Identity.Name;
            var studentId = await _enrollmentRepo.GetStudentIdByEmailAsync(userEmail);
            if (studentId == 0) return NotFound("Student profile not found.");

            var student = await _repo.GetStudentByIdAsync(studentId);
            var myEnrollments = await _enrollmentRepo.GetEnrollmentsByStudentAsync(studentId);

            ViewBag.MyEnrollments = myEnrollments;
            ViewBag.TotalRegistered = myEnrollments.Count();
            ViewBag.TotalCompleted = myEnrollments.Count(e => e.Grade != Grade.InProgress);

            return View(student);
        }
    }
}