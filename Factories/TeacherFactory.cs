using SIMS_Project.Models;
using System;

namespace SIMS_Project.Patterns
{
    public static class TeacherFactory
    {
        // Hàm tạo Teacher từ dòng CSV: FullName, TeacherCode, Email
        public static Teacher CreateFromCsv(string csvLine)
        {
            if (string.IsNullOrWhiteSpace(csvLine)) return null;

            var parts = csvLine.Split(',');
            if (parts.Length < 3) return null;

            return new Teacher
            {
                FullName = parts[0].Trim(),
                TeacherCode = parts[1].Trim(),
                Email = parts[2].Trim()
            };
        }
    }
}
