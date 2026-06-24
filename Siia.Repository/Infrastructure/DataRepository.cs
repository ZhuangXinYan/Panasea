using Dapper;
using Siia.DataCore.Infrastructure;
using Siia.DBRepository.Infrastructure;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Siia.Repository.Infrastructure
{
    public abstract class DataRepository
    {
        /// <summary>
        /// 查询时长
        /// </summary>
        public const int DefaultCommandTimeout = 300;

        #region 查询方法

        #region 获取单个
        /// <summary>
        /// 获取第一个
        /// </summary>
        /// <typeparam name="Result"></typeparam>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public Result QueryFirstOrDefault<Result>(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.QueryFirstOrDefault<Result>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取第一个
        /// </summary>
        /// <typeparam name="Result">返回结果</typeparam>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public async Task<Result> QueryFirstOrDefaultAsync<Result>(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.QueryFirstOrDefaultAsync<Result>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取第一个
        /// </summary>
        /// <typeparam name="Result">返回结果</typeparam>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public Result GetFirstOrDefault<Result>(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.QueryFirstOrDefault<Result>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取第一个
        /// </summary>
        /// <typeparam name="Result">返回结果</typeparam>
        /// <param name="sql">sql</param>
        /// <returns></returns>
        public async Task<Result> GetFirstOrDefaultAsync<Result>(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.QueryFirstOrDefaultAsync<Result>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        #endregion

        #region 获取集合

        /// <summary>
        /// 获取集合
        /// </summary>
        /// <typeparam name="Result"></typeparam>
        /// <param name="sql">sql</param>
        /// <returns></returns>
        public IEnumerable<Result> Query<Result>(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Query<Result>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取集合
        /// </summary>
        /// <typeparam name="Result"></typeparam>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public IEnumerable<Result> Query<Result>(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Query<Result>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取集合
        /// </summary>
        /// <typeparam name="Result"></typeparam>
        /// <param name="sql">sql</param>
        /// <returns></returns>
        public async Task<IEnumerable<Result>> QueryAsync<Result>(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.QueryAsync<Result>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 获取集合
        /// </summary>
        /// <typeparam name="Result"></typeparam>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <returns></returns>
        public async Task<IEnumerable<Result>> QueryAsync<Result>(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.QueryAsync<Result>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        #endregion

        #region Execute

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public int Execute(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Execute(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public int Execute(string sql, object param, bool isMain)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Execute(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public int Execute(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Execute(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public async Task<int> ExecuteAsync(string sql, object param)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.ExecuteAsync(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="param">参数</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public async Task<int> ExecuteAsync(string sql, object param, bool isMain)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.ExecuteAsync(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// 执行 返回影响行数，默认使用主库
        /// </summary>
        /// <param name="sql">sql</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public async Task<int> ExecuteAsync(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.ExecuteAsync(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        #endregion

        #region ExecuteScalar

        /// <summary>
        /// ExecuteScalar
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="sql">Sql</param>
        /// <param name="param">参数</param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public TResult ExecuteScalar<TResult>(string sql, object param, bool? IsMainDB = false)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.ExecuteScalar<TResult>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// ExecuteScalar
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public TResult ExecuteScalar<TResult>(string sql, bool? IsMainDB = false)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.ExecuteScalar<TResult>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// ExecuteScalar
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public async Task<TResult> ExecuteScalarAsync<TResult>(string sql, object param, bool? IsMainDB = false)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.ExecuteScalarAsync<TResult>(sql, param, commandTimeout: DefaultCommandTimeout);
            }
        }

        /// <summary>
        /// ExecuteScalar
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="IsMainDB">是否执行主库，true连接主库执行sql</param>
        /// <returns></returns>
        public async Task<TResult> ExecuteScalarAsync<TResult>(string sql)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.ExecuteScalarAsync<TResult>(sql, commandTimeout: DefaultCommandTimeout);
            }
        }

        #endregion

        #endregion

        #region 自定义sql分页查询--MySql数据库

        /// <summary>
        /// 分页数据 异步
        /// </summary>
        /// <param name="searchBaseModel">搜索基本</param>
        /// <param name="whereStr">条件</param>
        /// <param name="para">参数</param>
        /// <returns></returns>
        public virtual async Task<IPagedList<TView>> PageListAsync<TView>(string sql, BaseSearch searchBaseModel = null)
        {
            if (searchBaseModel == null)
            {
                throw new Exception("参数有误");
            }
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                try
                {
                    var _countSql = $" select count(1) as total from ({sql}) t; ";
                    var pageStr = $" select * from ({sql}) t order by t.{searchBaseModel.prop} {searchBaseModel.SortType} limit {searchBaseModel.offset},{searchBaseModel.pageSize} ;";
                    var _read = await conn.QueryMultipleAsync(_countSql + pageStr, searchBaseModel, commandTimeout: DefaultCommandTimeout);

                    var count = await _read.ReadFirstOrDefaultAsync<long>();
                    var list = await _read.ReadAsync<TView>();

                    return new PageList<TView>(list, (int)count, searchBaseModel);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        #endregion

        #region 存储过程

        /// <summary>
        /// 执行存储过程 默认执行主库
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<DynamicParameters> ExecuteStoredProcedureAsync(string sql, DynamicParameters param = null)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                await conn.ExecuteAsync(sql, param, commandTimeout: DefaultCommandTimeout, commandType: CommandType.StoredProcedure);
                return param;
            }
        }

        /// <summary>
        /// 执行存储过程 默认执行主库
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public DynamicParameters ExecuteStoredProcedure(string sql, DynamicParameters param = null)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                conn.Execute(sql, param, commandTimeout: DefaultCommandTimeout, commandType: CommandType.StoredProcedure);
                return param;
            }
        }

        /// <summary>
        /// 执行存储过程 默认执行主库
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TView>> StoredProcedureGetViewAsync<TView>(string sql, object param = null)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return await conn.QueryAsync<TView>(sql, param, commandTimeout: DefaultCommandTimeout, commandType: CommandType.StoredProcedure);
            }
        }

        /// <summary>
        /// 执行存储过程 默认执行主库
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public IEnumerable<TView> StoredProcedureGetView<TView>(string sql, object param = null)
        {
            using (IDbConnection conn = DataBaseConfig.GetSqlConnection())
            {
                return conn.Query<TView>(sql, param, commandTimeout: DefaultCommandTimeout, commandType: CommandType.StoredProcedure);
            }
        }

        #endregion
    }
}
