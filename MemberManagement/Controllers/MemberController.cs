using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Models;
using MemberManagement.Services;
using System.Security.Claims;
using Newtonsoft.Json;

namespace MemberManagement.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IDataService _dataService;
        private readonly IAuthService _authService;

        public MemberController(IDataService dataService, IAuthService authService)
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
            var members = await _dataService.GetAllMembersAsync();
            return View(members);
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult Create()
        {
            var member = new Member();
            return View(member);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Create(Member member)
        {
            if (!ModelState.IsValid)
            {
                return View(member);
            }

            // Validate MemberId format
            if (!member.IsValidMemberId())
            {
                ModelState.AddModelError("MemberId", "成员ID必须是11位数字");
                return View(member);
            }

            // Check if MemberId already exists
            var existingMembers = await _dataService.GetAllMembersAsync();
            if (existingMembers.Any(m => m.MemberId == member.MemberId))
            {
                ModelState.AddModelError("MemberId", "该成员ID已存在");
                return View(member);
            }

            // Validate Season and Group combination
            if (!member.IsValidGroup())
            {
                ModelState.AddModelError("Group", "所选分组与赛季不匹配");
                return View(member);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var username = User.Identity?.Name ?? "System";

            member.CreatedBy = userId;
            member.LastModifiedBy = userId;
            member.CreatedAt = DateTime.Now;
            member.LastModifiedAt = DateTime.Now;

            if (await _dataService.CreateMemberAsync(member))
            {
                // Log the create action
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "CreateMember",
                    Details = $"Created new member: {member.Name}",
                    EntityId = member.Id,
                    EntityType = "Member",
                    NewValues = JsonConvert.SerializeObject(member),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "成员创建成功";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "创建成员失败，请重试");
            return View(member);
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Edit(string id)
        {
            var member = await _dataService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Edit(string id, Member member)
        {
            if (id != member.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(member);
            }

            // Validate MemberId format
            if (!member.IsValidMemberId())
            {
                ModelState.AddModelError("MemberId", "成员ID必须是11位数字");
                return View(member);
            }

            // Check if MemberId already exists (excluding current member)
            var existingMembers = await _dataService.GetAllMembersAsync();
            if (existingMembers.Any(m => m.MemberId == member.MemberId && m.Id != member.Id))
            {
                ModelState.AddModelError("MemberId", "该成员ID已存在");
                return View(member);
            }

            // Validate Season and Group combination
            if (!member.IsValidGroup())
            {
                ModelState.AddModelError("Group", "所选分组与赛季不匹配");
                return View(member);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var username = User.Identity?.Name ?? "System";

            var originalMember = await _dataService.GetMemberByIdAsync(id);

            // Preserve creation info and update modification info
            member.CreatedBy = originalMember.CreatedBy;
            member.CreatedAt = originalMember.CreatedAt;
            member.LastModifiedBy = userId;
            member.LastModifiedAt = DateTime.Now;

            if (await _dataService.UpdateMemberAsync(member))
            {
                // Log the update action
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "UpdateMember",
                    Details = $"Updated member: {member.Name}",
                    EntityId = member.Id,
                    EntityType = "Member",
                    OldValues = JsonConvert.SerializeObject(originalMember),
                    NewValues = JsonConvert.SerializeObject(member),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "成员更新成功";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "更新成员失败，请重试");
            return View(member);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(string id)
        {
            var member = await _dataService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var username = User.Identity?.Name ?? "System";

            if (await _dataService.DeleteMemberAsync(id))
            {
                // Log the delete action
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "DeleteMember",
                    Details = $"Deleted member: {member.Name}",
                    EntityId = member.Id,
                    EntityType = "Member",
                    OldValues = JsonConvert.SerializeObject(member),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "成员删除成功";
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "删除成员失败，请重试";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(string id)
        {
            var member = await _dataService.GetMemberByIdAsync(id);
            if (member == null)
            {
                return NotFound();
            }
            return View(member);
        }
    }
}