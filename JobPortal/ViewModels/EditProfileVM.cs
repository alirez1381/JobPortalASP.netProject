using System.ComponentModel.DataAnnotations;

namespace JobPortal.ViewModels
{
    public class EditProfileVM
    {
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters")]
        public string? Firstname { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters")]
        public string? Lastname { get; set; }

        [StringLength(100, ErrorMessage = "Job title cannot exceed 100 characters")]
        public string? JobTitle { get; set; }

        [StringLength(200, ErrorMessage = "Languages cannot exceed 200 characters")]
        public string? Languages { get; set; }

        [Phone(ErrorMessage = "Invalid phone number")]
        public string? PhoneNumber { get; set; }

        [StringLength(100, ErrorMessage = "Location cannot exceed 100 characters")]
        public string? Location { get; set; }

        public byte[]? Image { get; set; }

        public byte[]? ResumeFile { get; set; }

        [DataType(DataType.Upload)]
      
        public IFormFile? NewImage { get; set; }

        [DataType(DataType.Upload)]
    
        public IFormFile? NewResumeFile { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [StringLength(1000, ErrorMessage = "About me cannot exceed 1000 characters")]
        public string? aboutme { get; set; }

    }
}
