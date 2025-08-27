using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Models;
using MemberManagement.Services;
using System.Security.Claims;

namespace MemberManagement.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        public DashboardController(IDataService dataService, IAuthService authService)
        {
            _dataService = dataService;
            _authService = authService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            // Get statistics
            var viewModel = new DashboardViewModel
            {
                TotalMembers = await _dataService.GetTotalMembersCountAsync(),
                ActiveMembers = await _dataService.GetActiveMembersCountAsync(),
                CanManageMembers = await _authService.IsAdminAsync(userId),
                CanViewAuditLogs = await _authService.IsSuperAdminAsync(userId),
                RecentMembers = await _dataService.GetAllMembersAsync() // TODO: Limit to recent 5
            };

            // Log the dashboard access
            var auditLog = new AuditLog
            {
                UserId = userId,
                Username = User.Identity?.Name,
                Action = "ViewDashboard",
                Details = "User accessed dashboard",
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            };
            await _dataService.CreateAuditLogAsync(auditLog);

            return View(viewModel);
        }
    }

    public class DashboardViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public bool CanManageMembers { get; set; }
        public bool CanViewAuditLogs { get; set; }
        public System.Collections.Generic.List<Member> RecentMembers { get; set; }
    }
}