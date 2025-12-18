using SIMS_Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public interface IClassRepository
    {
        Task<IEnumerable<Class>> GetAllClassesAsync();
        Task<Class?> GetClassByIdAsync(int id);
        Task AddClassAsync(Class classModel);
        Task UpdateClassAsync(Class classModel);
        Task DeleteClassAsync(int id);
        bool ClassExists(int id);
        // ...
        Task<IEnumerable<Class>> GetClassesByTeacherIdAsync(int teacherId);
    }
}