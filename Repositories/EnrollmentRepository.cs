using Microsoft.EntityFrameworkCore;
using SIMS_Project.Data;
using SIMS_Project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SIMS_Project.Repositories
{
    public class EnrollmentRepository : IEnrollmentRepository
    {
        private readonly SIMS_ProjectContext _context;

        public EnrollmentRepository(SIMS_ProjectContext context)
        {
            _context = context;
        }

        public async Task AddEnrollmentAsync(Enrollment enrollment)
        {
            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByStudentAsync(int studentId)
        {
            return await _context.Enrollments
                .Include(e => e.Class)
                .ThenInclude(c => c.Course) // Lấy luôn tên môn
                .Include(e => e.Class.Teacher) // Lấy luôn tên thầy
                .Where(e => e.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<bool> IsStudentEnrolledInClassAsync(int studentId, int classId)
        {
            return await _context.Enrollments
                .AnyAsync(e => e.StudentId == studentId && e.ClassId == classId);
        }

        public async Task<int> GetStudentIdByEmailAsync(string email)
        {
            var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == email);
            return student != null ? student.Id : 0;
        }

        public async Task<int> GetEnrollmentCountAsync(int classId)
        {
            return await _context.Enrollments.CountAsync(e => e.ClassId == classId);
        }
        public async Task<IEnumerable<Enrollment>> GetEnrollmentsByClassAsync(int classId)
        {
            return await _context.Enrollments
                .Include(e => e.Student) // Lấy thông tin SV
                .Include(e => e.Class)
                .Where(e => e.ClassId == classId)
                .ToListAsync();
        }

        public async Task<Enrollment> GetEnrollmentByIdAsync(int enrollmentId)
        {
            return await _context.Enrollments.FindAsync(enrollmentId);
        }

        public async Task UpdateEnrollmentAsync(Enrollment enrollment)
        {
            _context.Enrollments.Update(enrollment);
            await _context.SaveChangesAsync();
        }

    }
}