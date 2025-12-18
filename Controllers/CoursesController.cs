using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_Project.Models;
using SIMS_Project.Repositories;
using SIMS_Project.Helpers; // <--- QUAN TRỌNG: Thêm dòng này

namespace SIMS_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly ICourseRepository _courseRepo;
        private readonly ITeacherRepository _teacherRepo;

        public CoursesController(ICourseRepository courseRepo, ITeacherRepository teacherRepo)
        {
            _courseRepo = courseRepo;
            _teacherRepo = teacherRepo;
        }

        // --- CẬP NHẬT HÀM INDEX ĐỂ PHÂN TRANG ---
        public async Task<IActionResult> Index(int? pageNumber)
        {
            // 1. Lấy tất cả môn học
            var allCourses = await _courseRepo.GetAllCoursesAsync();

            // 2. Cấu hình phân trang (Ví dụ: 5 môn/trang cho dễ nhìn)
            int pageSize = 5;

            // 3. Cắt trang và trả về View
            return View(PaginatedList<Course>.Create(allCourses, pageNumber ?? 1, pageSize));
        }

        // GET: Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var course = await _courseRepo.GetCourseByIdAsync(id.Value);
            if (course == null) return NotFound();
            return View(course);
        }

        // GET: Courses/Create
        public async Task<IActionResult> Create()
        {
            await LoadTeachersToViewBag();
            return View();
        }

        // POST: Courses/Create (Giữ nguyên logic fix validation)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string Title, int Credits, int? TeacherId)
        {
            if (string.IsNullOrEmpty(Title))
                ModelState.AddModelError("Title", "Course Title is required");
            if (Credits < 1 || Credits > 10)
                ModelState.AddModelError("Credits", "Credits must be between 1 and 10");

            if (ModelState.IsValid)
            {
                try
                {
                    var newCourse = new Course
                    {
                        Title = Title,
                        Credits = Credits,
                        TeacherId = TeacherId
                    };

                    await _courseRepo.AddCourseAsync(newCourse);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi Database: " + ex.Message);
                }
            }

            await LoadTeachersToViewBag(TeacherId);
            return View(new Course { Title = Title, Credits = Credits, TeacherId = TeacherId });
        }

        // GET: Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var course = await _courseRepo.GetCourseByIdAsync(id.Value);
            if (course == null) return NotFound();

            await LoadTeachersToViewBag(course.TeacherId);
            return View(course);
        }

        // POST: Courses/Edit/5 (Giữ nguyên logic fix validation)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string Title, int Credits, int? TeacherId)
        {
            var existingCourse = await _courseRepo.GetCourseByIdAsync(id);
            if (existingCourse == null) return NotFound();

            if (string.IsNullOrEmpty(Title))
                ModelState.AddModelError("Title", "Course Title is required");

            if (ModelState.IsValid)
            {
                try
                {
                    existingCourse.Title = Title;
                    existingCourse.Credits = Credits;
                    existingCourse.TeacherId = TeacherId;

                    await _courseRepo.UpdateCourseAsync(existingCourse);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Update Error: " + ex.Message);
                }
            }

            await LoadTeachersToViewBag(TeacherId);
            existingCourse.Title = Title;
            existingCourse.Credits = Credits;
            existingCourse.TeacherId = TeacherId;

            return View(existingCourse);
        }

        // GET: Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var course = await _courseRepo.GetCourseByIdAsync(id.Value);
            if (course == null) return NotFound();
            return View(course);
        }

        // POST: Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _courseRepo.DeleteCourseAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadTeachersToViewBag(int? selectedId = null)
        {
            var teachers = await _teacherRepo.GetAllTeachersAsync();
            var teacherList = teachers.Select(t => new
            {
                Id = t.Id,
                DisplayText = $"{(string.IsNullOrEmpty(t.FullName) ? "No Name" : t.FullName)} ({t.TeacherCode})"
            });
            ViewData["TeacherId"] = new SelectList(teacherList, "Id", "DisplayText", selectedId);
        }
    }
}