using System.ComponentModel.DataAnnotations;

namespace JobPortal.ViewModels
{
    public class JobApplyVM
    {
        [Required]
        public int Jobid { get; set; }

        [Required(ErrorMessage = "Required skills are required")]
        [StringLength(300, ErrorMessage = "Skills cannot exceed 300 characters")]
        public string Requierdskills { get; set; }

        [Required(ErrorMessage = "Job location is required")]
        [StringLength(100, ErrorMessage = "Job location cannot exceed 100 characters")]
        public string Joblocation { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters")]
        public string FirstNAme { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters")]
        public string LastNAme { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Resume file is required")]
        [DataType(DataType.Upload)]
      
        public IFormFile resume { get; set; }

        [StringLength(2000, ErrorMessage = "Letter cannot exceed 2000 characters")]
        public string letter { get; set; }
    }
}
