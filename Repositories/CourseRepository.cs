using Microsoft.EntityFrameworkCore;
using SIMS_Project.Data;
using SIMS_Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly SIMS_ProjectContext _context;

        public CourseRepository(SIMS_ProjectContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            // Include Teacher để lấy thông tin giáo viên đi kèm
            return await _context.Courses.Include(c => c.Teacher).ToListAsync();
        }

        public async Task<Course> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .Include(c => c.Teacher)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task AddCourseAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateCourseAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCourseAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }

        public bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
        public bool CourseExistsByTitle(string title)
        {
            return _context.Courses.Any(c => c.Title.ToLower() == title.ToLower());
        }
    }
}