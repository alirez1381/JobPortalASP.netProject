using JobPortal.Areas.Identity.Data;
using JobPortal.IService;
using JobPortal.Models;
using JobPortal.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JobPortal.Controllers
{
    public class HomeController : Controller
    {
        JobPortalContext _db;
        UserManager<ApplicationUser> _userManager;
        SignInManager<ApplicationUser> _signInManager;
        private readonly IJobAnalyticsService _analytics;
        public HomeController(JobPortalContext db, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IJobAnalyticsService analytics)
        {
            _db = db;
            _userManager = userManager;
            _signInManager = signInManager;
            _analytics = analytics;
        }

        public async Task <IActionResult> Index()
        {
            List<Job> jobs = _db.Jobs.ToList();
            await _analytics.AddImpressionsAsync(jobs.Select(j => j.Id));
            return View(jobs);
        }

        public async Task<IActionResult> jobList()
        {
            List<Job> jobs = _db.Jobs.ToList();
            await _analytics.AddImpressionsAsync(jobs.Select(j => j.Id));
            return View(jobs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel  { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


       
    }
}
