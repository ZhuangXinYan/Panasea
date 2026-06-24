using Siia.DataCore.Account;
using Siia.IRepository;
using Siia.Repository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.Repository
{
    public class AccountsRoleMapRepository : BaseRepository<AccountsRoleMap, int>, IAccountsRoleMapRepository
    {
        /// <summary>
        /// 用户关联的角色
        /// </summary>
        /// <param name="AccountsId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<AccountsRoleMap>> GetAccountsRoleMap(int AccountsId)
        {
            var sql = $"select * from {base.TableName} where AccountsId = @AccountsId ";
            return await base.QueryAsync<AccountsRoleMap>(sql, new { AccountsId });
        }

        /// <summary>
        /// 用户关联的角色Id
        /// </summary>
        /// <param name="AccountsId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<int>> GetAccountsRoleId(int AccountsId)
        {
            var sql = $"select RoleId from {base.TableName} where AccountsId = @AccountsId ";
            return await base.QueryAsync<int>(sql, new { AccountsId });
        }

        /// <summary>
        /// 主键删除
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <returns></returns>
        public bool DeleteByIdList(IEnumerable<int> IdLsit)
        {
            var sql = $" delete from {base.TableName} where id in @IdLsit; ";

            return base.Execute(sql, new { IdLsit }) > 0;

        }
    }
}
