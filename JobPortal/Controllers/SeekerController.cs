using JobPortal.Areas.Identity.Data;
using JobPortal.IService;
using JobPortal.Models;
using JobPortal.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace JobPortal.Controllers
{

    public class SeekerController : Controller
    {
        JobPortalContext _db;
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> _signInManager;
        private readonly IJobAnalyticsService _analytics;

        private readonly IWebHostEnvironment _webHostEnvironment;

        public SeekerController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IWebHostEnvironment webHostEnvironment, IJobAnalyticsService analytics)
        {
            _db = db;
            this.userManager = userManager;
            _signInManager = signInManager;
            _webHostEnvironment = webHostEnvironment;
            _analytics = analytics;
        }

        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Dashboard()
        {
            ApplicationUser user = await userManager.GetUserAsync(User);
            if (user == null) { return Unauthorized(); }

            List<JobApplication> applicantJobs = _db.JobApplications.Include(u => u.Job).Include(u => u.JobSeeker).Where(u => u.JobSeekerId == user.Id).ToList();
            return View(applicantJobs);
        }
        public async Task<IActionResult> FavoriteList()
        {

            ApplicationUser user = await userManager.GetUserAsync(User);
            if (user == null) { return Unauthorized(); }
            var favoriteJobs = _db.FavoriteJobs.Include(u=>u.Job)
                                     .Where(u => u.SeekerId == user.Id)
                                     .ToList();
            return View(favoriteJobs);

        }



        [HttpPost]
        public async Task<IActionResult> AddFavorite(int jobId)
        {
            ApplicationUser user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }

            Job job = await _db.Jobs.FirstOrDefaultAsync(u => u.Id == jobId);

            if (job == null)
            {
                return NotFound();
            }


            bool alreadyExists = await _db.FavoriteJobs
                .AnyAsync(f => f.JobId == job.Id && f.SeekerId == user.Id);

            if (!alreadyExists)
            {
                FavoriteJob favoriteJob = new FavoriteJob()
                {
                    JobId = job.Id,
                    SeekerId = user.Id,

                };

                _db.FavoriteJobs.Add(favoriteJob);
                await _db.SaveChangesAsync();
            }


            return RedirectToAction("Dashboard");
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFavorite(int JobId)
        {
            ApplicationUser user = await userManager.GetUserAsync(User);

            if (user == null)
            {
                return Unauthorized();
            }
            FavoriteJob job = await _db.FavoriteJobs.FirstOrDefaultAsync(u => u.JobId == JobId && u.SeekerId == user.Id);
            if (job == null) { return NotFound(); }
            _db.FavoriteJobs.Remove(job);
            await _db.SaveChangesAsync();
            return RedirectToAction("FavoriteList");
        }
        public async Task<IActionResult> JobApply(int JobId)
        {
            await _analytics.AddApplyStartAsync(JobId);
            var Job = _db.Jobs.FirstOrDefault(x => x.Id == JobId);
            ApplicationUser user = await userManager.GetUserAsync(User);
            var model = new JobApplyVM()
            {
                Jobid = Job.Id,
                FirstNAme = user.Firstname,
                LastNAme = user.Lastname,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Joblocation = Job.Location,
                Requierdskills = Job.Skills,



            };


            return View(model);


        }
        [HttpPost, ActionName("jobApply")]

        public async Task<IActionResult> JobApplypost(JobApplyVM model)
        {


            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            



                string resumePath = null;

                if (model.resume != null && model.resume.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "resumes");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + model.resume.FileName;
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.resume.CopyToAsync(fileStream);
                    }

                    resumePath = "/resumes/" + uniqueFileName;
                }

                var application = new JobApplication
                {
                    JobId = model.Jobid,
                    JobSeekerId = user.Id,
                    jobApplicantStatus = SD.StatusPending,
                    AppliedOn = DateTime.UtcNow,
                    ResumePath = resumePath,
                    Letter = model.letter
                };

                _db.JobApplications.Add(application);
                await _db.SaveChangesAsync();

                await _analytics.AddApplicationSubmittedAsync(model.Jobid);
                TempData["Success"] = "Application submitted successfully!";
                return RedirectToAction("JobDetail", new { jobid = model.Jobid });
            }
          

        public async Task <IActionResult> jobDetail(int jobid)
        {
            await _analytics.AddDetailClickAsync(jobid);
            Job job = _db.Jobs.Find(jobid);
          
            var detail = new JobDtailVM()
            {
                jobid = jobid,
                maxSalary = job.MaxSalary,
                minSalary = job.MinSalary,
                email = job.Email,
                location = job.Location,
                ContractType = job.JobType.ToString(),
                jobtitel = job.Title,
                date = job.Created,
                ExprinceLevel = job.experiencelevel.ToString(),
                aboutjob = job.Description,
                logo = job.jobImage
            };
            return View(detail);

        }

        public async Task<IActionResult> CoverLetter(int applicationId)
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var application = await _db.JobApplications
                .Include(j => j.Job)
                .Include(j => j.JobSeeker)
                .FirstOrDefaultAsync(a => a.Id == applicationId && a.JobSeekerId == user.Id || a.Job.EmployerId == user.Id);

            if (application == null)
            {
                return NotFound();
            }

            var vm = new CoverLetterVM
            {
                FirstName = application.JobSeeker.Firstname,
                LastName = application.JobSeeker.Lastname,
                UserPhoneNumber = application.JobSeeker.PhoneNumber,
                UserLocation = application.Job.Location,
                Email = application.JobSeeker.Email,
                Letter = application.Letter,
                ResumePath = application.ResumePath,
                JobTitle = application.Job.Title,
                CompanyName = application.Job.CompanyName,
                image = application.JobSeeker.Image

            };

            return View(vm);
        }

        public IActionResult DownloadResume(string path)
        {
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, path.TrimStart('/'));
            var fileName = Path.GetFileName(filePath);
            return PhysicalFile(filePath, "application/pdf", fileName);
        }




    }
}
