using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_Project.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Title is required")]
        [Display(Name = "Course Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Credits")]
        [Range(1, 10, ErrorMessage = "Credits must be between 1 and 10")]
        public int Credits { get; set; }

        // Cho phép TeacherId null (nếu môn học chưa có giáo viên)
        public int? TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        // QUAN TRỌNG: Thêm dấu ? ở đây để báo hệ thống là Teacher có thể null
        public Teacher? Teacher { get; set; }

        // QUAN TRỌNG: Thêm dấu ? ở đây để báo Enrollments có thể null
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}