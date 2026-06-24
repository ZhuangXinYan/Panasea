using Siia.DataCore;
using Siia.IRepository.Infrastructure;
using Siia.Model;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    public interface IAccountsRepository : IBaseRepository<Accounts, int>
    {
        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<AccountsView>> GetAccountsView(AccountsSearch search);

        /// <summary>
        /// 批量禁用启用
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <param name="useid">操作人 </param>
        /// <returns></returns>
        Task<bool> ChangeStatus(IEnumerable<int> IdLsit, bool status, int useid);

        /// <summary>
        /// 根据用户名查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        Task<IEnumerable<Accounts>> GetByUserName(string username);
        /// <summary>
        /// 根据用户Id查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        Task<Accounts> GetById(int Id);

        /// <summary>
        /// 根据用户名查询
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        Task<IEnumerable<LoginAccountsView>> GetAccountsViewByName(string UserName);

        Task<bool> EditErrorTimesAsync(int id, int times, bool disabled = false);
    }
}
