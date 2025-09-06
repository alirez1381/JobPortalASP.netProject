using JobPortal.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace JobPortal.Areas.Identity.Data;

// Add profile data for application users by adding properties to the ApplicationUser class
public class ApplicationUser : IdentityUser
{
    public string Firstname { get; set; }
    public string Lastname  { get; set; }
    public string? JobTitle { get; set; }
    public string? AboutMe { get; set; }
    public string? Languages { get; set; }
    public string? Location { get; set; }
    public byte[]? Image { get; set; }
    public byte[]? ResumeFile { get; set; }
    public ICollection<Job> JobsPosted { get; set; }

    
    public ICollection<JobApplication> Applications { get; set; }


}

