using MySql.Data.MySqlClient;
using System.Data;
using System.Data.SqlClient;

namespace Siia.WindowsServices.Extensions
{
    /// <summary>
    /// 数据库连接辅助类
    /// </summary>
    public class DataBaseConfig
    {
        private static string DefaultSqlConnectionString => AppSettingsConfig.GetConnectionString("MySqlConnectionString");

        public static IDbConnection GetConnection(string connectionString = null)
        {            
            if (string.IsNullOrEmpty(connectionString)) connectionString = DefaultSqlConnectionString;
            var conn = new MySqlConnection(connectionString);            
            conn.Open();
            return conn;             
        }
    }
}
