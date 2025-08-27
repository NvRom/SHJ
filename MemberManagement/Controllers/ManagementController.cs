using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MemberManagement.Services;

namespace MemberManagement.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class ManagementController : Controller
    {
        private readonly IDataService _dataService;

        public ManagementController(IDataService dataService)
        {
            _dataService = dataService;
        }

        public IActionResult Index()
        {
            ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
            return View();
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            ViewData["Layout"] = "~/Views/Shared/_AdminLayout.cshtml";
        }
    }
}