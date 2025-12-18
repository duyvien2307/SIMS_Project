using SIMS_Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public interface ITeacherRepository
    {
        Task<IEnumerable<Teacher>> GetAllTeachersAsync();
        Task<Teacher> GetTeacherByIdAsync(int id);
        Task AddTeacherAsync(Teacher teacher);
        Task UpdateTeacherAsync(Teacher teacher);
        Task DeleteTeacherAsync(int id);
        bool TeacherExists(int id);
        bool TeacherExistsByEmail(string email);
    }
}