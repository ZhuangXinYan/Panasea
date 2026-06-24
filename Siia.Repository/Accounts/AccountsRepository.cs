using Siia.DataCore;
using Siia.IRepository;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Repository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.Repository
{
    public class AccountsRepository : BaseRepository<Accounts, int>, IAccountsRepository
    {
        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<AccountsView>> GetAccountsView(AccountsSearch search)
        {
            var sql = @"
                       select ac.*,map.roleName as RoleNameStr,mapId.roleid as roleIdStr,
                        acc.UserName as CreateUserName
                        from accounts ac
                        left join (select AccountsId,(select group_concat(RoleName Separator ',') as RoleName from
						(select map.AccountsId, roles.RoleName,roles.Id as roleid from accountsrolemap map
                        left join roles roles on map.RoleId = Roles.Id) as t
                        where t.AccountsId = map.AccountsId) as RoleName from accountsrolemap map group by AccountsId) map
                        on ac.Id = map.AccountsId
						left join (select AccountsId,
                        (select group_concat(roleid Separator ',') as roleid from(
                        select map.AccountsId,roles.Id as roleid from accountsrolemap map
                        left join roles roles on map.RoleId = Roles.Id) as t
                        where t.AccountsId = map.AccountsId) as roleid from accountsrolemap map group by AccountsId) mapId
                        on ac.Id = map.AccountsId and map.AccountsId = mapId.AccountsId
                        left join Accounts acc
                        on ac.CreateUserId = acc.Id
                        where ac.Isdelete <> 1 ";

            if (!string.IsNullOrEmpty(search.UserName))
            {
                sql += " and ac.username like @UserName ";
                search.UserName = $"%{search.UserName}%";
            }

            if (search.RoleId.HasValue)
            {
                sql += " and ac.Id in ( select AccountsId from AccountsRoleMap where RoleId = @RoleId  )  ";
            }

            return await base.PageListAsync<AccountsView>(sql,search);
        }

        /// <summary>
        /// 批量禁用启用
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <returns></returns>
        public async Task<bool> ChangeStatus(IEnumerable<int> IdLsit, bool status, int useid)
        {
            var sql = $" update {base.TableName} set Disabled = @status,UpdateTime = now(),UpdateUserId = @useid, ErrorTimes = 0 where id in @IdLsit; ";

            return await base.ExecuteAsync(sql, new { IdLsit, status, useid }) > 0;
        }

        /// <summary>
        /// 根据用户名查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Accounts>> GetByUserName(string username)
        {
            var sql = $"select * from {base.TableName} where isdelete <> 1 and username = @username ";
            return await base.QueryAsync<Accounts>(sql, new { username });
        }

        /// <summary>
        /// 根据用户Id查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<Accounts> GetById(int Id)
        {
            var sql = $"select * from {base.TableName} where id = @Id ";
            return await base.QueryFirstOrDefaultAsync<Accounts>(sql, new { Id });
        }

        /// <summary>
        /// 根据用户名密码查询
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public async Task<IEnumerable<LoginAccountsView>> GetAccountsViewByName(string UserName)
        {
            var sql = @"select ac.*,
                        acc.UserName as CreateUserName
                        from Accounts ac
                        left join Accounts acc
                        on ac.CreateUserId = acc.Id
                        where ac.isdelete <> 1 and ac.username = @UserName";

            return await base.QueryAsync<LoginAccountsView>(sql, new { UserName });
        }

        public async Task<bool> EditErrorTimesAsync(int id, int times, bool disabled = false)
        {
            var sql = "update Accounts set ErrorTimes = @times, disabled=@disabled where id = @id ";
            return (await ExecuteAsync(sql, new { id,times, disabled })) > 0;
        }
    }
}
