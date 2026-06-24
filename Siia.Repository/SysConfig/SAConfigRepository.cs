using Dapper;
using Siia.DataCore.DataModel;
using Siia.DBRepository.Infrastructure;
using Siia.IRepository;
using Siia.Model.Infrastructure;
using Siia.ModelViews.SearchView;
using Siia.ModelViews.Views;
using Siia.Repository.Infrastructure;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.Repository
{
    public class SAConfigRepository : BaseRepository<SAConfig, int>, ISAConfigRepository
    {
        public SAConfigRepository()
        {
        }

        #region 分页查询

        /// <summary>
        /// 单表分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<SAConfig>> GetPageListAsync(SAConfigSearch search)
        {
            if (search == null)
            {
                throw new Exception("查询参数错误");
            }

            #region 条件
            var sql = base.QuerySql();

            if (!string.IsNullOrEmpty(search.KeyName))
            {
                sql += " and KeyName like @KeyName ";
                search.KeyName = $"%{search.KeyName}%";
            }

            #endregion

            return await base.PageListAsync<SAConfig>(sql, search);
        }

        /// <summary>
        /// 分页查询,需组织SQL
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<SAConfigView>> GetPageViewListAsync(SAConfigSearch search)
        {
            if (search == null)
            {
                throw new Exception("查询参数错误");
            }

            string sql = base.QuerySql();

            if (!string.IsNullOrEmpty(search.KeyName))
            {
                sql += " and KeyName like @KeyName ";
                search.KeyName = $"%{search.KeyName}%";
            }

            return await base.PageListAsync<SAConfigView>(sql, search);
        }

        public async Task<SAConfig> QueryAsync(string KeyName)
        {
            var sql = $"select * from {TableName} where KeyName = @KeyName";
            using var conn = DataBaseConfig.GetSqlConnection();
            return await conn.QueryFirstOrDefaultAsync<SAConfig>(sql,new { KeyName});
        }

        #endregion
    }
}
