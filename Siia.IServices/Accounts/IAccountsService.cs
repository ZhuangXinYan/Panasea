using Siia.DataCore;
using Siia.Model;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IService
{
    public interface IAccountsService
    {
        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<AccountsView>> GetAccountsView(AccountsSearch search);

        /// <summary>
        /// 编辑用户
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        Task<RespondInfo> EditAccounts(EditAccountsView view, int Userid);

        /// <summary>
        /// 批量禁用启用
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <param name="Userid">操作人 </param>
        /// <returns></returns>
        Task<RespondInfo> ChangeStatus(IEnumerable<int> IdLsit, bool status, int Userid);
        Task<bool> DeleteByKeyAsync(int id,int operater);
        Task<bool> ChangePasswordAsync(int id, string pwd);
        

        /// <summary>
        /// 根据用户Id查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        Task<QueryAccountsView> GetById(int Id);

        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        Task<RespondView<LoginAccountsView>> UserLogin(string UserName, string Password);

    }
}
