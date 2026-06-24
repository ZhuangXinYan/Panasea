using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IService.Infrastructure;
using Siia.Model;
using Siia.Model.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siia.IService
{
    /// <summary>
    /// 菜单目录
    /// </summary>
    public interface IMenusService
    {
        /// <summary>
        /// 根据角色获取菜单
        /// </summary>
        /// <param name="roleid"></param>
        /// <returns></returns>
        Task<IEnumerable<MenusView>> GetNavMenusViewByRoleId(int roleid);

        /// <summary>
        /// 编辑菜单
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        Task<RespondInfo> EditMenu(Menus view);

        /// <summary>
        /// 树型菜单，选择
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<TreeView>> GetAllTreeView();

        /// <summary>
        /// 获取角色下菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<IEnumerable<int>> GetMemuIdByRoleId(int roleId);

        /// <summary>
        /// 展示
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<MenusTreeView>> QueryMenusTreeViews(int? parentId);

        /// <summary>
        /// 获取一级菜单
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<IntOptionView>> GetRootMenu();

        /// <summary>
        /// 菜单编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        Task<RespondInfo> EditMenu(MenusRequest view);

        /// <summary>
        /// 级联选择
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<TreeSelect>> QueryTreeSelect();

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="enable"></param>
        /// <returns></returns>
        Task<RespondInfo> UpdateEnable(int id, bool? enable = false);

        /// <summary>
        /// 获取个人菜单
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<IEnumerable<MenusView>> GetMenuListByUserId(int userid);

        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <returns></returns>
        Task<MenusTreeView> GetMenu(int id);
    }
}
