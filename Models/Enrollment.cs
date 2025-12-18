using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_Project.Models
{
    // Hệ điểm: F (Trượt), P (Đạt), M (Khá), D (Giỏi)
    public enum Grade
    {
        F, P, M, D, InProgress
    }

    public class Enrollment
    {
        [Key]
        public int Id { get; set; }

        public int ClassId { get; set; }
        [ForeignKey("ClassId")]
        public Class Class { get; set; }

        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        public Grade? Grade { get; set; } = SIMS_Project.Models.Grade.InProgress;

        // --- THÊM DÒNG NÀY ĐỂ FIX LỖI ĐỎ Ở CONTROLLER ---
        public bool IsLocked { get; set; } = false;
    }
}