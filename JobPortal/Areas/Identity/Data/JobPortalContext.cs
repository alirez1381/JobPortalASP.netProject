using JobPortal.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobPortal.Areas.Identity.Data;

public class JobPortalContext : IdentityDbContext<ApplicationUser>
{
    public JobPortalContext(DbContextOptions<JobPortalContext> options)
        : base(options)
    {
    }
   
    public DbSet<Job> Jobs { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet <FavoriteJob> FavoriteJobs { get; set; }
    public DbSet<JobMetricDaily> JobMetricsDaily { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobMetricDaily>()
            .HasIndex(x => new { x.JobId, x.Date })
            .IsUnique();

        modelBuilder.Entity<JobMetricDaily>()
            .Property(x => x.Date)
            .HasColumnType("date"); // در SQL Server: فقط تاریخ
    }
}
