using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Siia.IService;
using Siia.MobileWeb.Models;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.RedisCache;
using Siia.ThirdPartyService;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Siia.MobileWeb.Controllers
{
    [ServiceFilter(typeof(LogAttribute))]
    public class HomeController : AuthBaseController
    {

        #region IOC

        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            this._logger = logger;
        }

        #endregion

        #region views

        public IActionResult Index()
        {
            return View();
        }

        #endregion

        #region datas

        [HttpGet]
        [LogInfo("获取信息")]
        public IActionResult GetInfo()
        {

            return Json(new { Phone = "18721464674" });
        }

        #endregion



    }
}
