using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Models;
using MemberManagement.Services;
using System.Security.Claims;

namespace MemberManagement.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        public AdminController(IDataService dataService, IAuthService authService)
        {
            _dataService = dataService;
            _authService = authService;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            // 设置默认布局为_AdminLayout
            ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
        }

        public async Task<IActionResult> Index()
        {
            var users = await _dataService.GetAllUsersAsync();
            return View(users);
        }

        public IActionResult Create()
        {
            return View(new User { Role = UserRole.Admin });
        }

        [HttpPost]
        public async Task<IActionResult> Create([Bind("Username,Role")] User user, string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("password", "密码不能为空");
                return View(user);
            }

            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var existingUser = await _dataService.GetUserByUsernameAsync(user.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "用户名已存在");
                return View(user);
            }

            // Set required fields
            user.Id = Guid.NewGuid().ToString();
            user.CreatedAt = DateTime.Now;
            user.PasswordHash = _authService.HashPassword(password);

            if (await _dataService.CreateUserAsync(user))
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
                var currentUsername = User.Identity?.Name ?? "System";

                var auditLog = new AuditLog
                {
                    UserId = currentUserId,
                    Username = currentUsername,
                    Action = "CreateAdmin",
                    Details = $"Created new admin user: {user.Username}",
                    EntityId = user.Id,
                    EntityType = "User",
                    NewValues = Newtonsoft.Json.JsonConvert.SerializeObject(new { user.Username, user.Role }),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "管理员创建成功";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "创建管理员失败，请重试");
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _dataService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent deleting super admin
            if (user.Role == UserRole.SuperAdmin)
            {
                TempData["Error"] = "不能删除超级管理员";
                return RedirectToAction(nameof(Index));
            }

            if (await _dataService.DeleteUserAsync(id))
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
                var currentUsername = User.Identity?.Name ?? "System";

                var auditLog = new AuditLog
                {
                    UserId = currentUserId,
                    Username = currentUsername,
                    Action = "DeleteAdmin",
                    Details = $"Deleted admin user: {user.Username}",
                    EntityId = user.Id,
                    EntityType = "User",
                    OldValues = Newtonsoft.Json.JsonConvert.SerializeObject(new { user.Username, user.Role }),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "管理员删除成功";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "删除管理员失败，请重试";
            return RedirectToAction(nameof(Index));
        }
    }
}