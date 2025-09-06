using JobPortal.Areas.Identity.Data;
using JobPortal.Helpers;
using JobPortal.Models;
using JobPortal.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Drawing;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using System.Threading.Tasks;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace JobPortal.Controllers
{
    public class AccountController : Controller
    {
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        RoleManager<IdentityRole> RoleManager;
        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            RoleManager = roleManager;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        //jflo hqua dwdk agqb
        public async Task<IActionResult> RegisterConfirm(RegisterViewModel model)
        {
            ApplicationUser user = new ApplicationUser()
            {
                Email = model.Email,
                UserName = model.UserName,
                Firstname = model.Firstname,
                Lastname = model.Lastname,
            };
            IdentityResult result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, model.Role);
                HttpContext.Session.SetString("userid", user.Id);
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container{{font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;padding:20px;border-radius:8px;background-color:#f9f9f9;}}.btn{{display:inline-block;padding:10px 20px;background-color:#007bff;color:white;text-decoration:none;border-radius:5px;margin-top:20px;}}.footer{{font-size:12px;color:#888;margin-top:30px;}}</style></head><body><div class='container'><h2>Welcome to Smart Job Portal!</h2><p>Dear {user.UserName},</p><p>Thank you for registering on our platform. Please confirm your email address by clicking the button below:</p><a href='{link}' class='btn'>Confirm Email</a><p><div class='footer'><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "";

                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "";
                }
                return RedirectToAction("ResendEmail", "Account");
            }
            return RedirectToAction("Register");
        }
        [HttpGet]
        public IActionResult ExternalLogin(string provider, string role, string returnUrl = null)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { returnUrl, role });
            var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

       
        
        [HttpGet]
        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string role = null)
        {
            var info = await signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction("Login");

           
            var signInResult = await signInManager.ExternalLoginSignInAsync(
                info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

            ApplicationUser user;

            if (signInResult.Succeeded)
            {
             
                user = await userManager.FindByLoginAsync(info.LoginProvider, info.ProviderKey);
            }
            else
            {
               
                var email = info.Principal.FindFirstValue(ClaimTypes.Email) ?? "unknown@example.com";
                var givenName = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? "User";
                var familyName = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? "Unknown";

                
                user = await userManager.FindByEmailAsync(email);

                if (user == null)
                {
                   
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        Firstname = givenName,
                        Lastname = familyName,
                        EmailConfirmed = true 
                    };

                    var createResult = await userManager.CreateAsync(user);
                    if (!createResult.Succeeded)
                    {
                        foreach (var error in createResult.Errors)
                            ModelState.AddModelError("", error.Description);
                        return RedirectToAction("Login");
                    }

                   
                    await userManager.AddToRoleAsync(user, role ?? "Seeker");
                }

               
                var addLoginResult = await userManager.AddLoginAsync(user, info);
                if (!addLoginResult.Succeeded)
                {
                    
                    var existingLogins = await userManager.GetLoginsAsync(user);
                    if (!existingLogins.Any(l => l.LoginProvider == info.LoginProvider && l.ProviderKey == info.ProviderKey))
                    {
                        foreach (var error in addLoginResult.Errors)
                            ModelState.AddModelError("", error.Description);
                        return RedirectToAction("Login");
                    }
                }
            }

            
            if (await userManager.IsLockedOutAsync(user))
            {
                TempData["error"] = "Your account has been blocked by the admin.";
                return RedirectToAction("Login");
            }

           
            await signInManager.SignInAsync(user, isPersistent: false);

            
            var roles = await userManager.GetRolesAsync(user);

            if (roles.Contains("Employer"))
                return RedirectToAction("Dashboared", "Employer");
            else if (roles.Contains("Seeker"))
                return RedirectToAction("Index", "Home");
            else if (roles.Contains("admins"))
                return RedirectToAction("Dashboard", "Admin");

            
            return RedirectToAction("Index", "Home");
        }









        public async Task<ActionResult> UserEmailConfirm(String id, String token)
        {
            ApplicationUser user = await userManager.FindByIdAsync(id);
            var result = await userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                TempData["Message"] = " Your email has been confirmed successfully!";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData["Message"] = " The confirmation link has expired or is invalid. Please request a new one.";
                return RedirectToAction("ResendEmail", "Account");
            }
        }



        public IActionResult ResendEmail()
        {

            return View();
        }
        public async Task<IActionResult> ResendEmailConfirm()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Message"] = "Session expired. Please register again.";
                return RedirectToAction("Register");
            }
            ApplicationUser user = await userManager.FindByIdAsync(userId);
            if (user == null || user.EmailConfirmed)
            {
                TempData["Message"] = "User not found or already confirmed.";
                return RedirectToAction("Login");
            }
            else
            {
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container{{font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;padding:20px;border-radius:8px;background-color:#f9f9f9;}}.btn{{display:inline-block;padding:10px 20px;background-color:#007bff;color:white;text-decoration:none;border-radius:5px;margin-top:20px;}}.footer{{font-size:12px;color:#888;margin-top:30px;}}</style></head><body><div class='container'><h2>Welcome to Smart Job Portal!</h2><p>Dear {user.UserName},</p><p>Thank you for registering on our platform. Please confirm your email address by clicking the button below:</p><a href='{link}' class='btn'>Confirm Email</a><p><div class='footer'><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "Verification email sent!";
                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmail", "Account");

            }
        }
        public IActionResult Login()
        {
            return View();
        }
        public async Task<IActionResult> LoginConfirm(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(model.UserName);
                if (user == null)
                {
                    TempData["error"] = "User not found.";
                    return RedirectToAction("Login");
                }

                if (await userManager.IsLockedOutAsync(user))
                {
                    TempData["error"] = "Your account has been blocked by the admin.";
                    return RedirectToAction("Login");
                }

                var result = await signInManager.PasswordSignInAsync(user, model.Password, false, false);
                if (result.Succeeded)
                {
                    var roles = await userManager.GetRolesAsync(user);

                    if (roles.Contains("Employer"))
                    {
                        TempData["success"] = "Welcome Employer!";
                        return RedirectToAction("Dashboared", "Employer");
                    }
                    else if (roles.Contains("Seeker"))
                    {
                        TempData["success"] = "Welcome Seeker!";
                        return RedirectToAction("Index", "Home");
                    }
                    else if (roles.Contains("admins"))
                    {
                        TempData["success"] = "Welcome Admin!";
                        return RedirectToAction("Dashboard", "Admin");
                    }

                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["error"] = "Incorrect username or password.";
                    return RedirectToAction("Login");
                }
            }

            TempData["error"] = "Validation failed. Please check the form.";
            return RedirectToAction("Login");
        }


        public IActionResult ForgetPassword()
        {
            return View();
        }
        public async Task<IActionResult> ForgetPasswordLv2(string email)
        {
            ApplicationUser user = await userManager.FindByEmailAsync(email);
            if (user != null)
            {
                string token = await userManager.GeneratePasswordResetTokenAsync(user);
                MailMessage mailmessage = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mailmessage.Subject = "Reset Password";
                mailmessage.IsBodyHtml = true;
                string? Link = Url.Action("ResetPasswordLvlThree", "Account", new { id = user.Id, Token = token }, "https");
                mailmessage.Body = $@"<html><head><style>.container {{ font-family: Arial, sans-serif;max-width: 600px;margin: auto;border: 1px solid #ddd;padding: 20px;border-radius: 8px; background-color: #f9f9f9; }}.btn {{ display: inline-block; padding: 10px 20px; background-color: #28a745;color: white;text-decoration: none; border-radius: 5px;margin-top: 20px;}} .footer {{font-size: 12px;color: #888;margin-top: 30px;}}</style></head><body><div class='container'><h2>Password Reset Request</h2><p>Dear {user.UserName},</p><p>We received a request to reset your password for your account on <strong>Smart Job Portal</strong>.</p><p>Please click the button below to reset your password. This link will expire in 10 minutes for security purposes.</p><a href='{Link}' class='btn'>Reset Password</a><p>If the button doesn't work, you can also copy and paste the following link into your browser:</p><p><a href='{Link}'>{Link}</a></p><div class='footer'><p>If you didn't request a password reset, you can safely ignore this email.</p><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                ;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "fzpm mtix izhe jzhz");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mailmessage);
                    TempData["message"] = "Verification email sent!";
                }
                catch (Exception ex)
                {
                    TempData["message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmailForgetPass", "Account");
            }
            return RedirectToAction("ResetPasswordLvOne");
        }
        public IActionResult ForgetPasswordLv3(string id, string token)
        {
            HttpContext.Session.SetString("token", token);
            HttpContext.Session.SetString("id", id);
            return View();
        }
        public async Task<IActionResult> ForgetPasswordLv4(RestPasswordViewModel model)
        {
            var token = HttpContext.Session.GetString("token");
            var id = HttpContext.Session.GetString("id");
            ApplicationUser user = await userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["Message"] = "User not found.";
                return RedirectToAction("ForgetPassword", "Account");
            }
            IdentityResult result = await userManager.ResetPasswordAsync(user, token, model.Password);
            if (result.Succeeded)
            {
                TempData["message"] = "Password reset successful. You may now log in.";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                TempData["message"] = "Unable to reset password. Please ensure your reset link is valid and try again.";
                return RedirectToAction("Login", "Account");
            }
            return View();
        }
        public IActionResult ResendEmailForgetPass()
        {
            return View();
        }
        public async Task<IActionResult> ResendEmailForgetPassConfirm()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                TempData["Message"] = "Session expired. Please register again.";
                return RedirectToAction("Register");
            }
            ApplicationUser user = await userManager.FindByIdAsync(userId);
            if (user == null || user.EmailConfirmed)
            {
                TempData["Message"] = "User not found or already confirmed.";
                return RedirectToAction("Login");
            }
            else
            {
                MailMessage mail = new MailMessage("amirreza3tangestani@gmail.com", user.Email);
                mail.Subject = "Register Confirm";
                mail.IsBodyHtml = true;
                string token = await userManager.GeneratePasswordResetTokenAsync(user);
                string? link = Url.Action("UserEmailConfirm", "Account", new { id = user.Id, token = token }, "https");
                mail.Body = $@"<html><head><style>.container {{ font-family: Arial, sans-serif;max-width: 600px;margin: auto;border: 1px solid #ddd;padding: 20px;border-radius: 8px; background-color: #f9f9f9; }}.btn {{ display: inline-block; padding: 10px 20px; background-color: #28a745;color: white;text-decoration: none; border-radius: 5px;margin-top: 20px;}} .footer {{font-size: 12px;color: #888;margin-top: 30px;}}</style></head><body><div class='container'><h2>Password Reset Request</h2><p>Dear {user.UserName},</p><p>We received a request to reset your password for your account on <strong>Smart Job Portal</strong>.</p><p>Please click the button below to reset your password. This link will expire in 10 minutes for security purposes.</p><a href='{link}' class='btn'>Reset Password</a><p>If the button doesn't work, you can also copy and paste the following link into your browser:</p><p><a href='{link}'>{link}</a></p><div class='footer'><p>If you didn't request a password reset, you can safely ignore this email.</p><p>Regards,<br>Smart Job Portal Team</p></div></div></body></html>";
                ;
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("amirreza3tangestani@gmail.com", "jflo hqua dwdk agqb");
                smtp.EnableSsl = true;
                try
                {
                    smtp.Send(mail);
                    TempData["Message"] = "Verification email sent!";
                    await userManager.UpdateAsync(user);
                }
                catch (Exception ex)
                {
                    TempData["Message"] = "Failed to send email.";
                }
                return RedirectToAction("ResendEmailForgetPass", "Account");
            }
        }
        public async Task<IActionResult> EditProfile()
        {
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["error"] = "Please log in to your account first";

                return RedirectToAction("Login", "Account");
            }

            var model = new EditProfileVM
            {
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                JobTitle = user.JobTitle,
                Languages = user.Languages,
                PhoneNumber = user.PhoneNumber,
                Location = user.Location,
                Email = user.Email,
                Image = user.Image,
                ResumeFile = user.ResumeFile,
                aboutme = user.AboutMe,
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> EditProfilepost(EditProfileVM model)
        {
            ApplicationUser user = await userManager.GetUserAsync(User);
            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            user.PhoneNumber = model.PhoneNumber;
            user.Location = model.Location;
            user.ResumeFile = model.ResumeFile;
            user.JobTitle = model.JobTitle;
            user.Languages = model.Languages;
            user.AboutMe = model.aboutme;
            if (model.NewImage != null)
            {
                byte[] b = new byte[model.NewImage.Length];
                model.NewImage.OpenReadStream().Read(b);
                user.Image = ImageResiza(b, 150, 150);
            }
            if (model.NewResumeFile != null)
            {
                byte[] b = new byte[model.NewResumeFile.Length];
                model.NewResumeFile.OpenReadStream().Read(b);
                user.ResumeFile = b;
            }
            await userManager.UpdateAsync(user);
            var roles = await userManager.GetRolesAsync(user);

            if (roles.Contains("Employer"))
            {
                return RedirectToAction("Dashboared", "Employer");
            }
            else if (roles.Contains("Seeker"))
            {
                return RedirectToAction("Dashboard", "Seeker");
            }
            return RedirectToAction("Index", "Home");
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


        public async Task<IActionResult> ShowProfile()
        {
            ApplicationUser user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                TempData["error"] = "Please log in to your account first";
                return RedirectToAction("Login", "Account");
            }

            ShowProfileVM vm = new ShowProfileVM()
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

            return View(vm);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync(); 
            return RedirectToAction("Login", "Account"); 
        }

    }
}
