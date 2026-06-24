using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Siia.AdminWeb.Controllers;
using Siia.Common;
using Siia.IService;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Model.SysConfig;
using Siia.Service;

namespace Siia.AdminWeb.Areas.SaConfig.Controllers
{
    [Area("SaConfig")]
    public class AccountsRolesController : BaseController
    {
        #region 构造函数

        private readonly IAccountsService accountsService;
        private readonly IRoleService roleService;
        private readonly IMenusService menusService;

        public AccountsRolesController(
            IAccountsService accountsService,
            IRoleService roleService,
            IMenusService menusService
            )
        {
            this.accountsService = accountsService;
            this.roleService = roleService;
            this.menusService = menusService;
        }

        #endregion

        #region 视图

        /// <summary>
        /// 用户列表
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 编辑用户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult EditAccount(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <returns></returns>
        public IActionResult ChangePassword()
        {
            return View();
        }

        /// <summary>
        /// 角色列表
        /// </summary>
        /// <returns></returns>
        public IActionResult RoleList()
        {
            return View();
        }

        /// <summary>
        /// 编辑角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult EditRole(int id)
        {
            ViewBag.Id = id;
            return View();
        }

        /// <summary>
        /// 菜单
        /// </summary>
        /// <returns></returns>
        public IActionResult MemuList()
        {
            return View();
        }

        /// <summary>
        /// 编辑菜单
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult EditMenu(int id)
        {
            return View();
        }

        /// <summary>
        /// 角色权限设置
        /// </summary>
        /// <returns></returns>
        public IActionResult RightSet()
        {
            return View();
        }

        #endregion

        #region 用户方法

        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<JsonResult> GetAccountsView(AccountsSearch search)
        {
            return Json(await this.accountsService.GetAccountsView(search));
        }

        /// <summary>
        /// 编辑用户
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [LogInfo("编辑用户")]
        public async Task<JsonResult> EditAccounts(EditAccountsView view)
        {
            return Json(await this.accountsService.EditAccounts(view, UserId)); 
        }

        /// <summary>
        /// 根据用户Id查询数据
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetById(int Id)
        {
            return Json(await this.accountsService.GetById(Id));
        }      

        /// <summary>
        /// 批量禁用启用
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <returns></returns>
        [LogInfo("批量禁用启用")]
        public async Task<JsonResult> ChangeStatus(IEnumerable<int> IdLsit, bool status)
        {
            return Json(await this.accountsService.ChangeStatus(IdLsit, status, UserId));
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [LogInfo("删除用户")]
        [HttpPost]
        public async Task<JsonResult> DeleteAsync(int id)
        {
            var result = await accountsService.DeleteByKeyAsync(id, UserId);
            return Json(new RespondInfo() { Status = result, Message = result ? "删除成功" : "操作失败" });
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [LogInfo("修改密码")]
        [HttpPost]
        public async Task<JsonResult> ChangePwdAsync(ChangePasswordView view)
        {
            if (view.NewPassword != view.RePassword)
            {
                return Json(new RespondInfo() { Status = false, Message = "两次输入密码不一致" });
            }
            var user = await accountsService.GetById(UserId);
            var result = await accountsService.UserLogin(user?.UserName, view.OldPassword);
            if (!result.Status ?? false)
            {
                return Json(new RespondInfo() { Status = false, Message = result.Message });
            }
            var res = await accountsService.ChangePasswordAsync(result.Data.Id, view.NewPassword);
            return Json(new RespondInfo() { Status = res, Message = res ? "修改成功" : "操作失败" });

        }
        #endregion

        #region 角色

        /// <summary>
        /// 角色信息，用于下拉框
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetRoleList()
        {
            return Json(await this.roleService.GetRoleList());
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetRoleViewList(RoleSearch search)
        {
            return Json(await this.roleService.GetRoleViewList(search));
        }

        /// <summary>
        /// 编辑角色
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("编辑角色")]
        public async Task<JsonResult> EditRole(RoleView view)
        {
            return Json(await this.roleService.EditRole(view));
        }

        /// <summary>
        /// 获取角色
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetRole(int id)
        {
            return Json(await this.roleService.GetRole(id));
        }


        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [LogInfo("删除角色")]
        public async Task<JsonResult> deleteRole(int id)
        {
            var status = await this.roleService.DeleteAsync(id);

            return Json(new RespondInfo(status, (status ? "操作成功" : "操作失败")));
        }

        /// <summary>
        /// 批量禁用启用角色
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("删除角色")]
        public async Task<JsonResult> DisabledRole(IEnumerable<int> IdLsit, bool status)
        {
            return Json(await this.roleService.DisabledRole(IdLsit, status));
        }

        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <param name="menuList"></param>
        /// <param name="roleid"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("设置角色权限")]
        public async Task<JsonResult> SetRoleRight(IEnumerable<int> menuList, int roleid)
        {
            return Json(await this.roleService.SetRoleRight(menuList, roleid));
        }

        #endregion

    }
}