using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MemberManagement.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
    });

// Register services
builder.Services.AddScoped<IDataService, LiteDbDataService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Add memory cache
builder.Services.AddMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Create the data directory if it doesn't exist
var dataDir = Path.Combine(app.Environment.ContentRootPath, "Data");
if (!Directory.Exists(dataDir))
{
    Directory.CreateDirectory(dataDir);
}

// Initialize super admin user if not exists
using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<IDataService>();
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();

    var superAdmin = await dataService.GetUserByUsernameAsync("weixche");
    if (superAdmin == null)
    {
        var user = new MemberManagement.Models.User
        {
            Username = "weixche",
            PasswordHash = authService.HashPassword("Admin123!@#"), // Default password
            Role = MemberManagement.Models.UserRole.SuperAdmin,
            CreatedAt = DateTime.Now
        };
        await dataService.CreateUserAsync(user);
    }
}

app.Run();
