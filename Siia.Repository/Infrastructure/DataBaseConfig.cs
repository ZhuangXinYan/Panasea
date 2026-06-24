using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Siia.DBRepository.Infrastructure
{
    /// <summary>
    /// 配置数据库
    /// </summary>
    public static class DataBaseConfig
    {
        private static string DefaultSqlConnectionString = "";

        private static DBType _dBType;

        /// <summary>
        /// 使用mysql数据库
        /// </summary>
        /// <param name="services"></param>
        /// <param name="conString"></param>
        /// <returns></returns>
        public static IServiceCollection AddMySqlDB(this IServiceCollection services, string conString)
        {
            if (string.IsNullOrWhiteSpace(conString))
            {
                throw new Exception("数据库连接有误");
            }

            DefaultSqlConnectionString = conString;
            _dBType = DBType.mysql;

            return services;
        }

        /// <summary>
        /// 使用mssql数据库
        /// </summary>
        /// <param name="services"></param>
        /// <param name="conString"></param>
        /// <returns></returns>
        public static IServiceCollection AddMsSqlDB(this IServiceCollection services, string conString)
        {
            if (string.IsNullOrWhiteSpace(conString))
            {
                throw new Exception("数据库连接有误");
            }

            DefaultSqlConnectionString = conString;
            _dBType = DBType.mssql;

            return services;
        }

        /// <summary>
        /// 使用mysql数据库
        /// </summary>
        /// <param name="services"></param>
        /// <param name="conString"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseMySqlDB(this IApplicationBuilder app, string conString)
        {
            if (string.IsNullOrWhiteSpace(conString))
            {
                throw new Exception("数据库连接有误");
            }

            DefaultSqlConnectionString = conString;
            _dBType = DBType.mysql;

            return app;
        }

        /// <summary>
        /// 使用mssql数据库
        /// </summary>
        /// <param name="services"></param>
        /// <param name="conString"></param>
        /// <returns></returns>
        public static IApplicationBuilder UseMsSqlDB(this IApplicationBuilder app, string conString)
        {
            if (string.IsNullOrWhiteSpace(conString))
            {
                throw new Exception("数据库连接有误");
            }

            DefaultSqlConnectionString = conString;
            _dBType = DBType.mssql;

            return app;
        }

        
        /// <summary>
        /// 获取连接对象
        /// </summary>
        /// <param name="sqlConnectionString"></param>
        /// <returns></returns>
        public static IDbConnection GetSqlConnection(string sqlConnectionString = null, DBType? dBType = null)
        {
            if (string.IsNullOrWhiteSpace(sqlConnectionString))
            {
                sqlConnectionString = DefaultSqlConnectionString;
            }

            dBType = (dBType ?? _dBType);

            IDbConnection conn = null;
            if (dBType == DBType.mysql)
            {
                conn = new MySqlConnection(sqlConnectionString);
            }
            else if (dBType == DBType.mssql)
            {
                conn = new SqlConnection(sqlConnectionString);
            }

            conn.Open();
            return conn;
        }

    }

    /// <summary>
    /// 数据库类型
    /// </summary>
    public enum DBType
    {
        mssql,
        mysql
    }
}
