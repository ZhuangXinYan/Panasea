using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Siia.AdminWeb.Models;
using Siia.IService;
using Siia.RedisCache;
using System.Diagnostics;

namespace Siia.AdminWeb.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRoleService baseService;

        public HomeController(ILogger<HomeController> logger, IRoleService _baseService)
        {
            _logger = logger;
            this.baseService = _baseService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [LogInfo("获取用户名")]
        public IActionResult GetCurUserName()
        {
            return Json(new { name = base.UserName });
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
