using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Siia.IService;

namespace Siia.AdminWeb.Controllers
{
    public class NavMenuController : BaseController
    {
        #region IOC

        private readonly IMenusService menusService;

        public NavMenuController(IMenusService _menusService)
        {
            this.menusService = _menusService;
        }

        #endregion

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 获取导航
        /// </summary>
        /// <returns></returns>
        public async Task<JsonResult> GetNavMenus()
        {
            return Json(await this.menusService.GetMenuListByUserId(base.UserId));
        }
    }
}