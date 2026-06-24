using Microsoft.AspNetCore.Http;
using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.IService;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Service.Infrastructure;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Siia.Services
{
    /// <summary>
    /// 菜单目录
    /// </summary>
    public class MenusService : IMenusService
    {
        private readonly IMenusRepository _repository;
        private readonly IRoleMenuMapRepository roleMenuMapRepository;

        public MenusService(
            IMenusRepository repository,
            IRoleMenuMapRepository roleMenuMapRepository
            )
        {
            this._repository = repository;
            this.roleMenuMapRepository = roleMenuMapRepository;
        }

        /// <summary>
        /// 根据角色获取菜单
        /// </summary>
        /// <param name="roleid"></param>
        /// <returns></returns>
        public async Task<IEnumerable<MenusView>> GetNavMenusViewByRoleId(int roleid)
        {
            var allNav = await this._repository.GetAllAsync();
            if (allNav == null || !allNav.Any())
            {
                return null;
            }

            var result = allNav.Where(p => (p.Enabled ?? false) && (p.ParentId ?? 0) == 0).OrderBy(p => p.OrderId).Select(p => new MenusView
            {
                id = p.Id.ToString(),
                name = p.TreeText,
                url = (p.Url ?? "") + "?nodeid=" + p.Id + "&nodename=" + p.TreeText,
                info = p.TreeText,
                is_show = true,
                icon = p.Icon,
                childList = allNav.Where(sec => (sec.Enabled ?? false) && (sec.ParentId ?? 0) == p.Id).OrderBy(sec => sec.OrderId).Select(sec => new MenusView
                {
                    id = $"{p.Id}-{sec.Id}",
                    name = sec.TreeText,
                    url = (sec.Url ?? "") + "?nodeid=" + sec.Id + "&nodename=" + sec.TreeText,
                    info = sec.TreeText,
                    is_show = true,
                    icon = sec.Icon,
                    childList = allNav.Where(third => (third.Enabled ?? false) && (third.ParentId ?? 0) == sec.Id).OrderBy(third => third.OrderId).Select(third => new MenusView
                    {
                        id = $"{p.Id}-{sec.Id}-{third.Id}",
                        name = third.TreeText,
                        url = (third.Url ?? "") + "?nodeid=" + third.Id + "&nodename=" + third.TreeText,
                        info = third.TreeText,
                        icon = third.Icon,
                        is_show = true,
                    })
                })
            });

            return result;
        }

        /// <summary>
        /// 编辑菜单
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public async Task<RespondInfo> EditMenu(Menus view)
        {
            var result = new RespondInfo();
            if (view == null)
            {
                result.Message = "参数错误";
                return result;
            }

            var _view = await this._repository.GetByKeyAsync(view.Id);

            if (_view == null && view.Id > 0)
            {
                result.Message = "数据不存在";
                return result;
            }

            if (view.Id > 0)
            {
                result.Status = await this._repository.UpdateAsync(view);
            }
            else
            {
                result.Status = await this._repository.CreateAsync(view) > 0;
            }

            result.Message = (result.Status ?? false) ? "操作成功" : "操作失败";

            return result;
        }

        /// <summary>
        /// 树型菜单，选择
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<TreeView>> GetAllTreeView()
        {
            var allNav = await this._repository.GetAllAsync();
            if (allNav == null || !allNav.Any())
            {
                return null;
            }

            var result = allNav.Where(p => (p.Enabled ?? false) && (p.ParentId ?? 0) == 0).OrderBy(p => p.OrderId).Select(p => new TreeView
            {
                id = p.Id,
                label = p.TreeText,
                children = allNav.Where(sec => (sec.Enabled ?? false) && (sec.ParentId ?? 0) == p.Id).OrderBy(sec => sec.OrderId).Select(sec => new TreeView
                {
                    id = sec.Id,
                    label = sec.TreeText,
                    children = allNav.Where(third => (third.Enabled ?? false) && (third.ParentId ?? 0) == sec.Id).OrderBy(third => third.OrderId).Select(third => new TreeView
                    {
                        id = third.Id,
                        label = third.TreeText,
                    })
                })
            });

            return result;

        }

        /// <summary>
        /// 获取角色下菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<int>> GetMemuIdByRoleId(int roleId)
        {
            return await this.roleMenuMapRepository.GetMemuIdByRoleId(roleId);
        }

        /// <summary>
        /// 展示
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<MenusTreeView>> QueryMenusTreeViews(int? parentId)
        {
            var allNav = await this._repository.GetAllAsync();

            if (allNav == null || !allNav.Any())
            {
                return null;
            }

            var result = allNav.Where(p => (p.ParentId ?? 0) == (parentId ?? 0)).OrderBy(p => p.OrderId).Select(p => new MenusTreeView
            {
                Id = p.Id,
                TreeText = p.TreeText,
                Url = p.Url,
                Icon = p.Icon,
                OrderId = p.OrderId,
                ParentId = p.ParentId,
                Enabled = p.Enabled,
                children = allNav.Where(sec => (sec.ParentId ?? 0) == p.Id).OrderBy(sec => sec.OrderId).Select(sec => new MenusTreeView
                {
                    Id = sec.Id,
                    TreeText = sec.TreeText,
                    Url = sec.Url,
                    Enabled = sec.Enabled,
                    Icon = sec.Icon,
                    OrderId = sec.OrderId,
                    ParentPath = p.Id.ToString(),
                    ParentId = sec.ParentId,
                    children = allNav.Where(third => (third.ParentId ?? 0) == sec.Id).OrderBy(third => third.OrderId).Select(third => new MenusTreeView
                    {
                        Id = third.Id,
                        ParentId = third.ParentId,
                        TreeText = third.TreeText,
                        Url = third.Url,
                        Enabled = third.Enabled,
                        Icon = third.Icon,
                        OrderId = third.OrderId,
                        ParentPath = p.Id.ToString() + "," + sec.Id.ToString()
                    })
                })
            });
            return result;
        }

        /// <summary>
        /// 获取一级菜单
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntOptionView>> GetRootMenu()
        {
            var result = await this._repository.GetRootMenu();
            return result;
        }

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <returns></returns>
        public async Task<MenusTreeView> GetMenu(int id)
        {
            return await this._repository.GetMenu(id);
        }


        /// <summary>
        /// 菜单编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public async Task<RespondInfo> EditMenu(MenusRequest view)
        {
            var result = new RespondInfo(false);

            if (view == null)
            {
                result.Message = "";
                return result;
            }

            if (view.Id > 0)
            {
                await this._repository.UpdateAsync(view);
            }
            else
            {
                await this._repository.CreateAsync(view);
            }

            result.Message = "操作成功";
            result.Status = true;

            return result;
        }

        /// <summary>
        /// 级联选择
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<TreeSelect>> QueryTreeSelect()
        {
            var allNav = await this._repository.GetAllAsync();

            if (allNav == null || !allNav.Any())
            {
                return null;
            }

            var result = allNav.Where(p => (p.Enabled ?? false) && (p.ParentId ?? 0) == 0).OrderBy(p => p.OrderId).Select(p => new TreeSelect
            {
                value = p.Id,
                label = p.TreeText,
                children = allNav.Where(sec => (sec.Enabled ?? false) && (sec.ParentId ?? 0) == p.Id).OrderBy(sec => sec.OrderId).Select(sec => new TreeSelect
                {
                    value = sec.Id,
                    label = sec.TreeText,
                })
            });
            return result;

        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enable"></param>
        /// <returns></returns>
        public async Task<RespondInfo> UpdateEnable(int id, bool? enable = false)
        {
            var result = new RespondInfo(false);

            var view = await this._repository.GetByKeyAsync(id);

            if (view == null)
            {
                result.Message = "不存在";
                return result;
            }

            view.Enabled = enable;

            result.Status = await this._repository.UpdateAsync(view);
            result.Message = (result.Status ?? false) ? "操作成功" : "操作失败";

            return result;
        }

        /// <summary>
        /// 获取个人菜单
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<IEnumerable<MenusView>> GetMenuListByUserId(int userid)
        {
            var allNav = await this._repository.GetMenuListByUserId(userid);
            if (allNav == null || !allNav.Any())
            {
                return null;
            }

            var result = allNav.Where(p => (p.ParentId ?? 0) == 0).OrderBy(p => p.OrderId).Select(p => new MenusView
            {
                id = p.Id.ToString(),
                name = p.TreeText,
                url = (p.Url ?? "") + "?nodeid=" + p.Id + "&nodename=" + p.TreeText,
                info = p.TreeText,
                is_show = true,
                icon = p.Icon,
                childList = allNav.Where(sec => (sec.Enabled ?? false) && (sec.ParentId ?? 0) == p.Id).OrderBy(sec => sec.OrderId).Select(sec => new MenusView
                {
                    id = $"{p.Id}-{sec.Id}",
                    name = sec.TreeText,
                    url = (sec.Url ?? "") + "?nodeid=" + sec.Id + "&nodename=" + sec.TreeText,
                    info = sec.TreeText,
                    is_show = true,
                    icon = sec.Icon,
                    childList = allNav.Where(third => (third.Enabled ?? false) && (third.ParentId ?? 0) == sec.Id).OrderBy(third => third.OrderId).Select(third => new MenusView
                    {
                        id = $"{p.Id}-{sec.Id}-{third.Id}",
                        name = third.TreeText,
                        url = (third.Url ?? "") + "?nodeid=" + third.Id + "&nodename=" + third.TreeText,
                        info = third.TreeText,
                        icon = third.Icon,
                        is_show = true,
                    })
                })
            });

            return result;

        }
    }
}

