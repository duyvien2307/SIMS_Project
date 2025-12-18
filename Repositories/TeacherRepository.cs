using Microsoft.EntityFrameworkCore;
using SIMS_Project.Data;
using SIMS_Project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public class TeacherRepository : ITeacherRepository
    {
        private readonly SIMS_ProjectContext _context;

        public TeacherRepository(SIMS_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Teacher>> GetAllTeachersAsync()
        {
            return await _context.Teachers.ToListAsync();
        }

        public async Task<Teacher> GetTeacherByIdAsync(int id)
        {
            return await _context.Teachers.FindAsync(id);
        }

        public async Task AddTeacherAsync(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateTeacherAsync(Teacher teacher)
        {
            _context.Teachers.Update(teacher);
            await _context.SaveChangesAsync();
        }

        // --- HÀM DELETE ĐÃ ĐƯỢC NÂNG CẤP ---
        public async Task DeleteTeacherAsync(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                // 1. Gỡ giáo viên khỏi các Môn học (Courses)
                // Tìm các môn học do giáo viên này phụ trách
                var courses = await _context.Courses.Where(c => c.TeacherId == id).ToListAsync();
                foreach (var course in courses)
                {
                    // Set thành null (Không xóa môn học, chỉ bỏ người phụ trách)
                    course.TeacherId = null;
                }

                // 2. Xử lý các Lớp học (Classes)
                // Tìm các lớp do giáo viên này dạy
                var classes = await _context.Classes.Where(c => c.TeacherId == id).ToListAsync();
                foreach (var c in classes)
                {
                    // Vì hiện tại Class yêu cầu TeacherId bắt buộc (int), nên ta buộc phải XÓA lớp học này
                    // (Nếu muốn giữ lớp, bạn cần sửa Model Class cho TeacherId thành int? giống Course)
                    _context.Classes.Remove(c);
                }

                // 3. Sau khi dọn dẹp quan hệ, tiến hành xóa Giáo viên
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
        }

        public bool TeacherExists(int id)
        {
            return _context.Teachers.Any(e => e.Id == id);
        }

        public bool TeacherExistsByEmail(string email)
        {
            return _context.Teachers.Any(e => e.Email == email);
        }
    }
}