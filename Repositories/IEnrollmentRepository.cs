using SIMS_Project.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public interface IEnrollmentRepository
    {
        Task AddEnrollmentAsync(Enrollment enrollment);
        Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(int studentId);
        Task<bool> IsStudentEnrolledInClassAsync(int studentId, int classId);
        Task<int> GetStudentIdByEmailAsync(string email); // Helper để lấy ID sinh viên từ Email đăng nhập
        Task<int> GetEnrollmentCountAsync(int classId); // Đếm sĩ số hiện tại
        Task<IEnumerable<Enrollment>> GetEnrollmentsByClassAsync(int classId);
        Task<Enrollment> GetEnrollmentByIdAsync(int enrollmentId);
        Task UpdateEnrollmentAsync(Enrollment enrollment);
    }
}
