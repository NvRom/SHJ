using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Services;

namespace MemberManagement.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AuditController : Controller
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        public AuditController(IDataService dataService, IAuthService authService)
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
            var logs = await _dataService.GetAuditLogsAsync();
            return View(logs);
        }

        public async Task<IActionResult> UserLogs(string userId)
        {
            var user = await _dataService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.Username = user.Username;
            var logs = await _dataService.GetAuditLogsByUserAsync(userId);
            return View(logs);
        }

        public async Task<IActionResult> EntityLogs(string entityId, string entityType)
        {
            if (string.IsNullOrEmpty(entityId) || string.IsNullOrEmpty(entityType))
            {
                return BadRequest();
            }

            ViewBag.EntityId = entityId;
            ViewBag.EntityType = entityType;

            string entityName = "";
            if (entityType == "Member")
            {
                var member = await _dataService.GetMemberByIdAsync(entityId);
                if (member != null)
                {
                    entityName = member.Name;
                }
            }
            else if (entityType == "User")
            {
                var user = await _dataService.GetUserByIdAsync(entityId);
                if (user != null)
                {
                    entityName = user.Username;
                }
            }

            ViewBag.EntityName = entityName;
            var logs = await _dataService.GetAuditLogsAsync();
            // Filter logs for specific entity
            logs = logs.FindAll(l => l.EntityId == entityId && l.EntityType == entityType);
            return View(logs);
        }
    }
}