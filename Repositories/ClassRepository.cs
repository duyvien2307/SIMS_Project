using Microsoft.EntityFrameworkCore;
using SIMS_Project.Data;
using SIMS_Project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public class ClassRepository : IClassRepository
    {
        private readonly SIMS_ProjectContext _context;

        public ClassRepository(SIMS_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Class>> GetAllClassesAsync()
        {
            return await _context.Classes
                .Include(c => c.Course)
                .Include(c => c.Teacher)
                .ToListAsync();
        }

        public async Task<Class?> GetClassByIdAsync(int id)
        {
            return await _context.Classes
                .Include(c => c.Course)
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddClassAsync(Class classModel)
        {
            _context.Classes.Add(classModel);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateClassAsync(Class classModel)
        {
            _context.Classes.Update(classModel);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteClassAsync(int id)
        {
            var classItem = await _context.Classes.FindAsync(id);
            if (classItem != null)
            {
                _context.Classes.Remove(classItem);
                await _context.SaveChangesAsync();
            }
        }

        public bool ClassExists(int id)
        {
            return _context.Classes.Any(e => e.Id == id);
        }

        // --- THỰC THI HÀM MỚI ---
        public async Task<IEnumerable<Class>> GetClassesByTeacherIdAsync(int teacherId)
        {
            return await _context.Classes
                .Include(c => c.Course)  // Lấy tên môn học
                .Include(c => c.Teacher) // Lấy tên giáo viên
                .Where(c => c.TeacherId == teacherId) // Lọc theo ID giáo viên
                .ToListAsync();
        }
    }
}