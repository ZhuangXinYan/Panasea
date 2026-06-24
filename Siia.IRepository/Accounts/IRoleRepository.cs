using Siia.DataCore.DataModel.Account;
using Siia.IRepository.Infrastructure;
using Siia.Model;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    /// <summary>
    /// 角色
    /// </summary>
    public interface IRoleRepository : IBaseRepository<Roles, int>
    {
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<RoleView>> GetRoleViewList(RoleSearch search);

        /// <summary>
        /// 根据角色ID获取信息
        /// </summary>
        /// <param name="IdList"></param>
        /// <returns></returns>
        Task<IEnumerable<Roles>> GetListByIDList(IEnumerable<int> IdList);

        /// <summary>
        /// 禁用角色
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        Task<bool?> DisabledRole(IEnumerable<int> IdLsit, bool status);

        Task<IEnumerable<int>> GetListById(IEnumerable<int> IdList);
    }
}
