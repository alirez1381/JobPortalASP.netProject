using JobPortal;
using JobPortal.Areas.Identity.Data;
using JobPortal.IService;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Connection string
var connectionString = builder.Configuration.GetConnectionString("JobPortalContextConnection")
                       ?? throw new InvalidOperationException("Connection string 'JobPortalContextConnection' not found.");

// DbContext
builder.Services.AddDbContext<JobPortalContext>(options =>
    options.UseSqlServer(connectionString));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<JobPortalContext>()
.AddDefaultTokenProviders();

// Token lifespan
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
{
    options.TokenLifespan = TimeSpan.FromMinutes(10);
});

// Scoped services
builder.Services.AddScoped<IJobAnalyticsService, JobAnalyticsService>();

// Controllers and session
builder.Services.AddControllersWithViews();
builder.Services.AddSession();

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogle(googleOptions =>
{
    googleOptions.ClientId = "975571497032-379di3o9s4udi2aqnncj2j471riiuu3m.apps.googleusercontent.com";
    googleOptions.ClientSecret = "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"; // جایگزین با کلاینت Secret واقعی
    googleOptions.ClaimActions.MapJsonKey(ClaimTypes.GivenName, "given_name");
    googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Surname, "family_name");
    googleOptions.ClaimActions.MapJsonKey(ClaimTypes.Email, "email");
});

var app = builder.Build();

// Role seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await RoleInitializer.SeedRolesAsync(services);
}

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication(); // قبل از Authorization
app.UseAuthorization();

app.UseSession();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
