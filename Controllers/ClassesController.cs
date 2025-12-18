using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_Project.Models;
using SIMS_Project.Repositories;
using SIMS_Project.Helpers;

namespace SIMS_Project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClassesController : Controller
    {
        private readonly IClassRepository _classRepo;
        private readonly ICourseRepository _courseRepo;
        private readonly ITeacherRepository _teacherRepo;

        public ClassesController(IClassRepository classRepo, ICourseRepository courseRepo, ITeacherRepository teacherRepo)
        {
            _classRepo = classRepo;
            _courseRepo = courseRepo;
            _teacherRepo = teacherRepo;
        }

        // --- CẬP NHẬT HÀM INDEX ĐỂ PHÂN TRANG ---
        public async Task<IActionResult> Index(int? pageNumber)
        {
            // 1. Lấy tất cả lớp học
            var allClasses = await _classRepo.GetAllClassesAsync();

            // 2. Cấu hình phân trang (Ví dụ: 5 lớp/trang)
            int pageSize = 5;

            // 3. Cắt trang và trả về View
            return View(PaginatedList<Class>.Create(allClasses, pageNumber ?? 1, pageSize));
        }

        // GET: Classes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var classModel = await _classRepo.GetClassByIdAsync(id.Value);
            if (classModel == null) return NotFound();
            return View(classModel);
        }

        // GET: Classes/Create
        public async Task<IActionResult> Create()
        {
            await LoadViewData();
            return View();
        }

        // POST: Classes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string ClassName, int MaxCapacity, ClassStatus Status, int CourseId, int TeacherId)
        {
            if (string.IsNullOrEmpty(ClassName))
                ModelState.AddModelError("ClassName", "Class Name is required");
            if (MaxCapacity < 1)
                ModelState.AddModelError("MaxCapacity", "Capacity must be greater than 0");

            if (ModelState.IsValid)
            {
                try
                {
                    var newClass = new Class
                    {
                        ClassName = ClassName,
                        MaxCapacity = MaxCapacity,
                        Status = Status,
                        CourseId = CourseId,
                        TeacherId = TeacherId
                    };

                    await _classRepo.AddClassAsync(newClass);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi Database: " + ex.Message);
                }
            }

            await LoadViewData(CourseId, TeacherId);
            return View(new Class { ClassName = ClassName, MaxCapacity = MaxCapacity, Status = Status, CourseId = CourseId, TeacherId = TeacherId });
        }

        // GET: Classes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var classModel = await _classRepo.GetClassByIdAsync(id.Value);
            if (classModel == null) return NotFound();

            await LoadViewData(classModel.CourseId, classModel.TeacherId);
            return View(classModel);
        }

        // POST: Classes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string ClassName, int MaxCapacity, ClassStatus Status, int CourseId, int TeacherId)
        {
            var existingClass = await _classRepo.GetClassByIdAsync(id);
            if (existingClass == null) return NotFound();

            if (string.IsNullOrEmpty(ClassName))
                ModelState.AddModelError("ClassName", "Class Name is required");

            if (ModelState.IsValid)
            {
                try
                {
                    existingClass.ClassName = ClassName;
                    existingClass.MaxCapacity = MaxCapacity;
                    existingClass.Status = Status;
                    existingClass.CourseId = CourseId;
                    existingClass.TeacherId = TeacherId;

                    await _classRepo.UpdateClassAsync(existingClass);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Update Error: " + ex.Message);
                }
            }

            await LoadViewData(CourseId, TeacherId);

            existingClass.ClassName = ClassName;
            existingClass.MaxCapacity = MaxCapacity;
            existingClass.Status = Status;
            existingClass.CourseId = CourseId;
            existingClass.TeacherId = TeacherId;

            return View(existingClass);
        }

        // GET: Classes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var classModel = await _classRepo.GetClassByIdAsync(id.Value);
            if (classModel == null) return NotFound();
            return View(classModel);
        }

        // POST: Classes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _classRepo.DeleteClassAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadViewData(int? selectedCourseId = null, int? selectedTeacherId = null)
        {
            ViewData["CourseId"] = new SelectList(await _courseRepo.GetAllCoursesAsync(), "Id", "Title", selectedCourseId);
            ViewData["TeacherId"] = new SelectList(await _teacherRepo.GetAllTeachersAsync(), "Id", "FullName", selectedTeacherId);
        }
    }
}