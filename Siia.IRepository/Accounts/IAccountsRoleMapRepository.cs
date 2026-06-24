using Siia.DataCore.Account;
using Siia.IRepository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    public interface IAccountsRoleMapRepository : IBaseRepository<AccountsRoleMap, int>
    {
        /// <summary>
        /// 用户关联的角色
        /// </summary>
        /// <param name="AccountsId"></param>
        /// <returns></returns>
        Task<IEnumerable<AccountsRoleMap>> GetAccountsRoleMap(int AccountsId);

        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <returns></returns>
        bool DeleteByIdList(IEnumerable<int> IdLsit);

        Task<IEnumerable<int>> GetAccountsRoleId(int AccountsId);
    }
}
