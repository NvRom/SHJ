using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Models;
using MemberManagement.Services;

namespace MemberManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IDataService _dataService;

        public AccountController(IAuthService authService, IDataService dataService)
        {
            _authService = authService;
            _dataService = dataService;
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, string returnUrl = null)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "用户名和密码不能为空");
                return View();
            }

            var (success, user) = await _authService.ValidateUserAsync(username, password);
            if (!success || user == null)
            {
                ModelState.AddModelError("", "用户名或密码错误");
                return View();
            }

            // Create claims for the user
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // Update last login time
            user.LastLoginAt = DateTime.Now;
            await _dataService.UpdateUserAsync(user);

            // Log the login action
            var auditLog = new AuditLog
            {
                UserId = user.Id,
                Username = user.Username,
                Action = "Login",
                Details = "User logged in successfully",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };
            await _dataService.CreateAuditLogAsync(auditLog);

            return RedirectToLocal(returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = User.Identity?.Name;

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(username))
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "Logout",
                    Details = "User logged out",
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);
            }

            return RedirectToAction("Login");
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Dashboard");
        }
    }
}