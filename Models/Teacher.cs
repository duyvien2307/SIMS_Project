using System.ComponentModel.DataAnnotations;

namespace SIMS_Project.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Teacher Code is required")]
        [Display(Name = "Teacher Code")]
        public string TeacherCode { get; set; } // Mã giảng viên (VD: GV001)

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        // Bạn có thể thêm Department (Khoa) nếu muốn, tạm thời mình giữ đơn giản giống Student
        // public string Department { get; set; }
    }
}