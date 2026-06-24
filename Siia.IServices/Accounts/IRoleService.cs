using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.IService.Infrastructure;
using Siia.Model;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IService
{
    public interface IRoleService
    {
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<RoleView>> GetRoleViewList(RoleSearch search);

        /// <summary>
        /// 编辑角色
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        Task<RespondInfo> EditRole(RoleView view);

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// 获取角色
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<IntOptionView>> GetRoleList();

        /// <summary>
        /// 禁用角色
        /// </summary>
        /// <param name="IdList"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<RespondInfo> DisabledRole(IEnumerable<int> IdList, bool status);

        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <param name="menuList"></param>
        /// <param name="roleid"></param>
        /// <returns></returns>
        Task<RespondInfo> SetRoleRight(IEnumerable<int> menuList, int roleid);

        /// <summary>
        /// 根据id获取角色数据
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<Roles> GetRole(int id);

    }
}
