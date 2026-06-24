using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Siia.AdminWeb.Controllers;
using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IService;
using Siia.Model;
using Siia.Model.Infrastructure;

namespace Siia.AdminWeb.Areas.SaConfig.Controllers
{
    [Area("SaConfig")]
    public class MenuController : BaseController
    {
        #region IOC

        private readonly IMenusService menusService;

        public MenuController(IMenusService menusService)
        {
            this.menusService = menusService;
        }

        #endregion

        #region view

        /// <summary>
        /// 列表
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <returns></returns>
        public IActionResult Edit()
        {
            return View();
        }


        #endregion

        /// <summary>
        /// 树型菜单，选择
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetAllTreeView()
        {
            return Json(await this.menusService.GetAllTreeView());
        }

        /// <summary>
        /// 获取角色下菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetMemuIdByRoleId(int roleId)
        {
            return Json(await this.menusService.GetMemuIdByRoleId(roleId));
        }

        /// <summary>
        /// 展示
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> QueryMenusTreeViews(int? parentId)
        {
            return Json(await this.menusService.QueryMenusTreeViews(parentId));
        }

        /// <summary>
        /// 获取一级菜单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetRootMenu()
        {
            return Json(await this.menusService.GetRootMenu());
        }


        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetMenu(int id)
        {
            return Json(await this.menusService.GetMenu(id));
        }

        /// <summary>
        /// 菜单编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("编辑菜单")]
        public async Task<JsonResult> EditMenu(MenusRequest view)
        {
            return Json(await this.menusService.EditMenu(view));
        }

        /// <summary>
        /// 级联选择
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> QueryTreeSelect()
        {
            return Json(await this.menusService.QueryTreeSelect());
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enable"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("更新菜单状态")]
        public async Task<JsonResult> UpdateEnable(int id, bool? enable = false)
        {
            return Json(await this.menusService.UpdateEnable(id, enable));
        }
    }
}