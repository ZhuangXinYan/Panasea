using Siia.DataCore.Account;
using Siia.IRepository;
using Siia.Repository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.Repository
{
    public class RoleMenuMapRepository : BaseRepository<RoleMenuMap, int>, IRoleMenuMapRepository
    {

        /// <summary>
        /// 获取角色下菜单ID
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<int>> GetMemuIdByRoleId(int roleId)
        {
            var sql = $" select MenuId from {base.TableName} where RoleId = @roleId";

            return await base.QueryAsync<int>(sql, new { roleId });
        }



        /// <summary>
        /// 获取角色下菜单
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<RoleMenuMap>> GetMemuByRoleId(int roleId)
        {
            var sql = $" select * from {base.TableName} where RoleId = @roleId";

            return await base.QueryAsync<RoleMenuMap>(sql, new { roleId });
        }

    }
}
