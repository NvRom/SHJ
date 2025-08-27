using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Models;
using MemberManagement.Services;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Markdig;

namespace MemberManagement.Controllers
{
    public class WikiController : Controller
    {
        private readonly IDataService _dataService;
        private readonly MarkdownPipeline _markdownPipeline;

        public WikiController(IDataService dataService)
        {
            _dataService = dataService;
            _markdownPipeline = new MarkdownPipelineBuilder()
                .UseAdvancedExtensions()
                .Build();
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Category(WikiCategory category)
        {
            var pages = await _dataService.GetWikiPagesByCategoryAsync(category);
            ViewBag.Category = category;
            return View(pages);
        }

        public async Task<IActionResult> Page(string id)
        {
            var page = await _dataService.GetWikiPageByIdAsync(id);
            if (page == null)
            {
                return NotFound();
            }

            // 使用 Markdig 将 Markdown 转换为 HTML，同时保留原始HTML标签
            page.Content = Markdown.ToHtml(page.Content ?? "", _markdownPipeline);
            return View(page);
        }

        public IActionResult Create(WikiCategory category)
        {
            var page = new WikiPage { Category = category };
            return View(page);
        }

        [HttpPost]
        public async Task<IActionResult> Create(WikiPage page)
        {
            if (!ModelState.IsValid)
            {
                return View(page);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var username = User.Identity?.Name ?? "System";

            page.CreatedBy = userId;
            page.LastModifiedBy = userId;
            page.CreatedAt = DateTime.Now;
            page.LastModifiedAt = DateTime.Now;

            // 保存原始内容
            page.Content = page.Content ?? "";

            if (await _dataService.CreateWikiPageAsync(page))
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "CreateWikiPage",
                    Details = $"Created wiki page: {page.Title}",
                    EntityId = page.Id,
                    EntityType = "WikiPage",
                    NewValues = Newtonsoft.Json.JsonConvert.SerializeObject(new { page.Title, page.Category }),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "Wiki页面创建成功";
                return RedirectToAction(nameof(Category), new { category = page.Category });
            }

            ModelState.AddModelError("", "创建Wiki页面失败，请重试");
            return View(page);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var page = await _dataService.GetWikiPageByIdAsync(id);
            if (page == null)
            {
                return NotFound();
            }
            return View(page);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(string id, WikiPage page)
        {
            if (id != page.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(page);
            }

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "System";
            var username = User.Identity?.Name ?? "System";

            var originalPage = await _dataService.GetWikiPageByIdAsync(id);

            // Preserve creation info and update modification info
            page.CreatedBy = originalPage.CreatedBy;
            page.CreatedAt = originalPage.CreatedAt;
            page.LastModifiedBy = userId;
            page.LastModifiedAt = DateTime.Now;

            // 保存原始内容
            page.Content = page.Content ?? "";

            if (await _dataService.UpdateWikiPageAsync(page))
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Username = username,
                    Action = "UpdateWikiPage",
                    Details = $"Updated wiki page: {page.Title}",
                    EntityId = page.Id,
                    EntityType = "WikiPage",
                    OldValues = Newtonsoft.Json.JsonConvert.SerializeObject(new { originalPage.Title, originalPage.Category }),
                    NewValues = Newtonsoft.Json.JsonConvert.SerializeObject(new { page.Title, page.Category }),
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
                };
                await _dataService.CreateAuditLogAsync(auditLog);

                TempData["Success"] = "Wiki页面更新成功";
                return RedirectToAction(nameof(Page), new { id = page.Id });
            }

            ModelState.AddModelError("", "更新Wiki页面失败，请重试");
            return View(page);
        }

        [HttpPost]
        public IActionResult Preview(string content)
        {
            content = content ?? "";
            var html = Markdown.ToHtml(content, _markdownPipeline);
            return Json(new { html });
        }
    }
}