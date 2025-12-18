using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIMS_Project.Models
{
    public enum ClassStatus
    {
        Open = 1,   // Đang mở đăng ký
        Closed = 0  // Đã đóng/Kết thúc
    }

    public class Class
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Class Name is required")]
        [Display(Name = "Class Name")]
        public string ClassName { get; set; } // Tên lớp (VD: C# Sáng 2-4-6)

        [Required]
        [Display(Name = "Max Capacity")]
        [Range(1, 200, ErrorMessage = "Capacity must be between 1 and 200")]
        public int MaxCapacity { get; set; } // Số lượng tối đa

        [Display(Name = "Status")]
        public ClassStatus Status { get; set; } = ClassStatus.Open; // Mặc định là Mở

        // Khóa ngoại - Mã môn học
        [Required]
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        // Khóa ngoại - Tên giảng viên
        [Required]
        public int TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public Teacher Teacher { get; set; }
    }
}
