using Siia.DataCore.Account;
using Siia.IRepository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    public interface IRoleMenuMapRepository : IBaseRepository<RoleMenuMap, int>
    {

        /// <summary>
        /// 获取角色下菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<IEnumerable<int>> GetMemuIdByRoleId(int roleId);

        /// <summary>
        /// 获取角色下菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<IEnumerable<RoleMenuMap>> GetMemuByRoleId(int roleId);

    }
}
