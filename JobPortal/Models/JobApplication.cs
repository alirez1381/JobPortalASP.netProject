using JobPortal;
using JobPortal.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;

public class JobApplication
{
    public int Id { get; set; }

   
    
    public DateTime AppliedOn { get; set; } = DateTime.UtcNow;

    // ارتباط با Job
    public int JobId { get; set; }
    [ForeignKey("JobId")]
    public Job Job { get; set; }

    // ارتباط با Seeker
    public string? JobSeekerId { get; set; }
    [ForeignKey("JobSeekerId")]
    public ApplicationUser? JobSeeker { get; set; }
    public string ResumePath { get; set; }
    public string Letter {  get; set; }

    public string jobApplicantStatus { get; set; } = SD.StatusPending;
}
