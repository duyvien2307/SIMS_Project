using SIMS_Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public interface ICourseRepository
    {
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course> GetCourseByIdAsync(int id);
        Task AddCourseAsync(Course course);
        Task UpdateCourseAsync(Course course);
        Task DeleteCourseAsync(int id);
        bool CourseExists(int id);
        bool CourseExistsByTitle(string title);
    }
}