using System.ComponentModel.DataAnnotations;

namespace SIMS_Project.ViewModels
{
    public class UploadFileViewModel
    {
        [Required(ErrorMessage = "Please select a file.")]
        [Display(Name = "Upload CSV File")]
        public IFormFile File { get; set; }
    }
}