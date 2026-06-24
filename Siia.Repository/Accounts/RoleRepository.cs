using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NPOI.SS.UserModel;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Repository.Infrastructure;

namespace Siia.Repository
{
    /// <summary>
    /// 角色
    /// </summary>
    public class RoleRepository : BaseRepository<Roles, int>, IRoleRepository
    {
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<RoleView>> GetRoleViewList(RoleSearch search)
        {
            var sql = @"select role.*,ac.username 
                        from roles role
                        left join accounts ac
                        on role.createuserid = ac.id  
                        where 1 = 1 and role.IsDelete <> 1 ";

            if (!string.IsNullOrEmpty(search.RoleName))
            {
                sql += " and role.RoleName like @RoleName ";
                search.RoleName = $"%{search.RoleName}%";
            }

            return await base.PageListAsync<RoleView>(sql, search);
        }

        /// <summary>
        /// 逻辑删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public override async Task<int> DeleteByKeyAsync(int key)
        {
            var sql = $"update {base.TableName} set IsDelete = 1 where id =@key; ";
            return await base.ExecuteAsync(sql, new { key });
        }

        /// <summary>
        /// 根据角色ID获取信息
        /// </summary>
        /// <param name="IdList"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Roles>> GetListByIDList(IEnumerable<int> IdList)
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where IsDelete <> 1 and id in @IdList;  ";

            return await base.QueryAsync<Roles>(sql, new { IdList });
        }

        /// <summary>
        /// 根据角色ID获取信息
        /// </summary>
        /// <param name="IdList"></param>
        /// <returns></returns>
        public async Task<IEnumerable<int>> GetListById(IEnumerable<int> IdList)
        {
            string sql = $" select id  from roles where IsDelete <> 1 and id in @IdList;  ";

            return await base.QueryAsync<int>(sql, new { IdList });
        }


        /// <summary>
        /// 禁用角色
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<bool?> DisabledRole(IEnumerable<int> IdLsit, bool status)
        {
            string sql = $"update {base.TableName} set Disabled = @status where id in @IdLsit ";

            return await base.ExecuteAsync(sql, new { IdLsit, status }) > 0;
        }



    }
}
