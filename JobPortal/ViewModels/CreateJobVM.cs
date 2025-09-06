using System.ComponentModel.DataAnnotations;
using static Job;

namespace JobPortal.ViewModels
{
    public class CreateJobVM
    {
        public int Id { get; set; }

        // مشخصات اصلی
        [Required(ErrorMessage = "Job title is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters")]
        public string Title { get; set; }

        [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Job type is required")]
        public JobTypeEnum JobType { get; set; }

        [Required(ErrorMessage = "Location is required")]
        [StringLength(100)]
        public string Location { get; set; }

        [Required(ErrorMessage = "Skills are required")]
        [StringLength(500, ErrorMessage = "Skills cannot exceed 500 characters")]
        public string Skills { get; set; }

        [Range(0, 1000000, ErrorMessage = "Min salary must be between 0 and 1,000,000")]
        public float MinSalary { get; set; }

        [Range(0, 1000000, ErrorMessage = "Max salary must be between 0 and 1,000,000")]
        
        public float MaxSalary { get; set; }

        public DateTime Created { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Experience level is required")]
        public ExperienceLevel experiencelevel { get; set; }

        [Url(ErrorMessage = "Website must be a valid URL")]
        public string Website { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Email is not valid")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Company name is required")]
        [StringLength(150)]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "Company status is required")]
        public CompanyStutusEnum CompanyStutus { get; set; }

        public string? EmployerId { get; set; }

        [Required(ErrorMessage = "Job image is required")]
        [DataType(DataType.Upload)]
        
        public IFormFile JobImage { get; set; }
    }
}
