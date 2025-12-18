namespace SIMS_Project.ViewModels
{
    public class DashboardViewModel
    {
        // --- ADMIN STATS ---
        public int TotalStudents { get; set; }
        public int TotalTeachers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalClasses { get; set; }
        public int OpenClasses { get; set; }

        // --- STUDENT STATS ---
        public int StudentRegistered { get; set; }
        public int StudentCompleted { get; set; }

        // --- TEACHER STATS (Mới) ---
        public int TeacherClasses { get; set; }
        public int TeacherStudents { get; set; }
        public int TeacherPendingGrades { get; set; } // Số bài chưa chấm
    }
}