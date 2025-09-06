using JobPortal.Areas.Identity.Data;
using JobPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Stripe;
using System.Drawing;
using System.Threading.Tasks;

namespace JobPortal.Controllers
{
    public class EmployerController : Controller

    {
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        public EmployerController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Dashboared()
        {
            var user = await _userManager.GetUserAsync(User);
            var since = DateTime.UtcNow.Date.AddDays(-30);

            var jobsWithMetrics = await (from j in _db.Jobs
                                         where j.EmployerId == user.Id
                                         join m in _db.JobMetricsDaily.Where(x => x.Date >= since)
                                         on j.Id equals m.JobId into g
                                         from gm in g.DefaultIfEmpty()
                                         group gm by new { j.Id, j.CompanyName, j.Title, j.Status, j.CompanyStutus, j.Created } into grp
                                         select new JobWithMetricsVM
                                         {
                                             Id = grp.Key.Id,
                                             CompanyName = grp.Key.CompanyName,
                                             Title = grp.Key.Title,
                                             Status = grp.Key.Status,
                                             CompanyStutus = grp.Key.CompanyStutus.ToString(),
                                             Created = grp.Key.Created,
                                             Impressions = grp.Sum(x => x != null ? x.Impressions : 0),
                                             DetailClicks = grp.Sum(x => x != null ? x.DetailClicks : 0),
                                             ApplyStarts = grp.Sum(x => x != null ? x.ApplyStarts : 0),
                                             ApplicationsSubmitted = grp.Sum(x => x != null ? x.ApplicationsSubmitted : 0),
                                         }).ToListAsync();

            var vm = new EmployerDashboardVM
            {
                Jobs = jobsWithMetrics,
                TopByApplications = jobsWithMetrics.OrderByDescending(j => j.ApplicationsSubmitted).FirstOrDefault(),
                TopByDetailClicks = jobsWithMetrics.OrderByDescending(j => j.DetailClicks).FirstOrDefault(),
                TopByCtr = jobsWithMetrics.Where(j => j.Impressions >= 50)
                                          .OrderByDescending(j => j.CTR)
                                          .FirstOrDefault()
            };

            return View(vm);
        }




        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> ShowJobApplicantProfile(string applicantId)
        {
            if (string.IsNullOrEmpty(applicantId))
                return NotFound();

     
            var user = await _userManager.FindByIdAsync(applicantId);
            if (user == null)
                return NotFound();

          
            var model = new ApplicantProfileViewModel
            {
                FirstName = user.Firstname,
                LastName = user.Lastname,
                AboutMe = user.AboutMe,
                UserLocation = user.Location,
                image = user.Image,
                Email = user.Email,
                UserPhoneNumber = user.PhoneNumber,
                Language = user.Languages
              
            };

            return View(model);
        }







        [HttpGet]
        [Authorize(Roles = "Employer")]
        public IActionResult CreateJob()
        {
            return View();
        }
        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> CreateJob(CreateJobVM model)
        {

            var employer = await _userManager.GetUserAsync(User);
            if (employer == null)
            {
                return RedirectToAction("Account", "login");
            }

            if (ModelState.IsValid)
            {
                Job job = new()
                {
                    Title = model.Title,
                    Description = model.Description,
                    MaxSalary = model.MaxSalary,
                    MinSalary = model.MinSalary,
                    CompanyName = model.CompanyName,
                    Email = model.Email,
                    JobType = model.JobType,
                    Skills = model.Skills,
                    Website = model.Website,
                    EmployerId = employer.Id,
                    Created = DateTime.Now,
                    experiencelevel = model.experiencelevel,
                    Location = model.Location,
                    CompanyStutus= model.CompanyStutus,
                    Status = SD.StatusPending

                };
                if (model.JobImage != null)
                {
                    byte[] b = new byte[model.JobImage.Length];
                    model.JobImage.OpenReadStream().Read(b);
                    job.jobImage = ImageResiza(b, 100, 100); 


                }

                _db.Jobs.Add(job);
                await _db.SaveChangesAsync();
                TempData["success"] = "Operetion was succesfull";

            }
            return View();

        }


        byte[] ImageResiza(byte[] imageBytes, int width, int height)
        {
            using var memoryStream = new MemoryStream(imageBytes);
            using var image = Image.FromStream(memoryStream);

          
            int cropSize = Math.Min(image.Width, image.Height);

            
            int cropX = (image.Width - cropSize) / 2;
            int cropY = (image.Height - cropSize) / 2;

            using var croppedBitmap = new Bitmap(cropSize, cropSize);
            using (var g = Graphics.FromImage(croppedBitmap))
            {
                g.DrawImage(image, new Rectangle(0, 0, cropSize, cropSize),
                    new Rectangle(cropX, cropY, cropSize, cropSize),
                    GraphicsUnit.Pixel);
            }

          
            using var resizedBitmap = new Bitmap(croppedBitmap, width, height);
            using var thumbnailStream = new MemoryStream();
            resizedBitmap.Save(thumbnailStream, System.Drawing.Imaging.ImageFormat.Jpeg);

            return thumbnailStream.ToArray();
        }



        [HttpGet]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            Job job = await _db.Jobs.FirstOrDefaultAsync(x => x.Id == id);
            return View(job);


        }
        [HttpPost, ActionName("DeleteJob")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> DeleteJobPost(int id)
        {
            if (ModelState.IsValid)
            {
                Job job = _db.Jobs.FirstOrDefault(u => u.Id == id);
                if (job == null)
                {
                    return NotFound();
                }

                _db.Remove(job);
                _db.SaveChanges();
                TempData["success"] = "Operetion was succesfull";
                return RedirectToAction("Dashboared");
            }
            else
            {
              
                
               TempData["error"] = "Operetion was error";
                return RedirectToAction("DeleteJob");
                
            }

        }
        [HttpGet]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> EditJob(int id)
        {
            var job = await _db.Jobs.FirstOrDefaultAsync(x => x.Id == id);
            if (job == null) return NotFound();

            var vm = new EditJobVM
            {
                Id = job.Id,
                Title = job.Title,
                Description = job.Description,
                MaxSalary = job.MaxSalary,
                MinSalary = job.MinSalary,
                CompanyName = job.CompanyName,
                Email = job.Email,
                JobType = job.JobType,
                Skills = job.Skills,
                Website = job.Website,
                experiencelevel = job.experiencelevel,
                Location = job.Location,
                CompanyStutus = job.CompanyStutus,
              





            };

            return View(vm);
    }
        [HttpPost, ActionName("EditJob")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> EditJobPost(EditJobVM model)
        {
                var user = await _userManager.GetUserAsync(User);

            var job = await _db.Jobs.FirstOrDefaultAsync(u => u.Id == model.Id);
            if (job == null) return NotFound();

            if (ModelState.IsValid)
            {
                job.Title = model.Title;
                job.Description = model.Description;
                job.MaxSalary = model.MaxSalary;
                job.MinSalary = model.MinSalary;
                job.CompanyName = model.CompanyName;
                job.Email = model.Email;
                job.JobType = model.JobType;
                job.Skills = model.Skills;
                job.Website = model.Website;
                job.experiencelevel = model.experiencelevel;
                job.Location = model.Location;
                job.EmployerId = user.Id;
                job.CompanyStutus = model.CompanyStutus;


                if (model.JobImage != null)
                {
                    using var ms = new MemoryStream();
                    await model.JobImage.CopyToAsync(ms);
                    job.jobImage = ms.ToArray();
                }

                _db.Jobs.Update(job);
                await _db.SaveChangesAsync();
                TempData["success"] = "Operetion was succesfull";
                return RedirectToAction("Dashboared");
            }
            else
            {
                TempData["error"] = "Operetion was error";
            }

            return View(model);
        }
        public IActionResult JobApplicant(int id)
        {
            var persons = _db.JobApplications
                .Include(a => a.JobSeeker)
                .Where(b => b.JobId == id)
                .ToList();

            return View(persons);
        }


        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> ChangeJobApplicantStatus(int id, string status)
        {
           
            var application = await _db.JobApplications.FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
            {
                return NotFound(); 
            }

            
            application.jobApplicantStatus = status;

           
            _db.JobApplications.Update(application);
            await _db.SaveChangesAsync();

            
            return RedirectToAction("JobApplicant", new { id = application.JobId });
        }



    }
}
