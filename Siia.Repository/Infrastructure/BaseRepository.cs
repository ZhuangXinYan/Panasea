using Siia.DataCore.DataModel.BaseModel;
using Siia.DataCore.Infrastructure;
using Siia.IRepository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using TableInfoAttribute = Siia.DataCore.Infrastructure.TableInfoAttribute;

namespace Siia.Repository.Infrastructure
{
    public class BaseRepository<T, TKey> : DataRepository, IBaseRepository<T, TKey> where T : class, IBaseModel<TKey>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseRepository()
        {
            var _tableInfo = this.GetTableBaseInfo();

            if (_tableInfo == null)
            {
                throw new Exception("系统异常");
            }

            this.TableName = _tableInfo.TableName;
            this.ColumnNameDic = _tableInfo.ColumnNameDic;
            this.KeyCate = _tableInfo.KeyCate;
            this.KeyColName = _tableInfo.KeyColName;
            this.NoKeyColumnNameDic = _tableInfo.NoKeyColumnNameDic;
            this.LogicDeleteColumn = _tableInfo.LogicDeleteColumn;
        }

      
        #region 表名称及字段属性
        /// <summary>
        /// 表名称
        /// </summary>
        public string TableName { get; private set; }

        /// <summary>
        /// 对应列明 key对应属性，value TableColumn
        /// </summary>
        public Dictionary<string, string> ColumnNameDic { get; private set; }

        /// <summary>
        /// 无主键对应
        /// </summary>
        public Dictionary<string, string> NoKeyColumnNameDic { get; private set; }

        /// <summary>
        /// 主键属性名称
        /// </summary>
        public string KeyCate { get; private set; }

        /// <summary>
        /// 主键表字段名
        /// </summary>
        public string KeyColName { get; private set; }

        /// <summary>
        /// 逻辑删除字段
        /// </summary>
        public string LogicDeleteColumn { get; private set; }


        #endregion

        #region 基础方法

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual int DeleteByKey(IEnumerable<TKey> keys)
        {
            string sql = $"delete from {this.TableName} where {this.KeyColName} in @keys;";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql = $"update {this.TableName} set {this.LogicDeleteColumn} = 1 where {this.KeyColName} in @keys;";
            }

            return base.Execute(sql, new { keys }, true);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual int DeleteByKey(TKey key)
        {
            string sql = $"delete from {this.TableName} where {this.KeyColName} = @key";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql = $"update {this.TableName} set {this.LogicDeleteColumn } = 1 where {this.KeyColName} = @key;";
            }

            return base.Execute(sql, new { key }, true);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual int Create(T entity)
        {
            string sql = $"insert into {this.TableName} ( { string.Join(",", this.NoKeyColumnNameDic.Select(p => p.Value)) } )" +
                               $"values ( {string.Join(",", this.NoKeyColumnNameDic.Select(p => "@" + p.Key))} );SELECT @@identity;";
            return base.ExecuteScalar<int>(sql, entity, true);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        public virtual int Create(IEnumerable<T> List)
        {
            string sql = $"insert into {this.TableName} ( { string.Join(",", this.NoKeyColumnNameDic.Select(p => p.Value)) } )" +
                               $"values ( {string.Join(",", this.NoKeyColumnNameDic.Select(p => "@" + p.Key))} );";

            return base.Execute(sql, List, true);
        }

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<T> GetAll()
        {
            return base.Query<T>(this.QuerySql(), true);
        }

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <returns></returns>
        public virtual bool Update(T entity)
        {
            return base.Execute(this.UpdateSql(), entity, true) > 0;
        }

        /// <summary>
        /// 修改实体集合
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <returns></returns>
        public virtual bool Update(IEnumerable<T> EntityList)
        {
            return base.Execute(this.UpdateSql(), EntityList, true) > 0;
        }

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual T GetByKey(TKey keys)
        {
            string sql = this.QuerySql();

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql += $" and {this.LogicDeleteColumn } <> 1 ";
            }

            sql += $"{this.KeyColName} = @keys ";

            return base.QueryFirstOrDefault<T>(sql, new { keys });
        }

        #endregion

        #region 异步方法

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual async Task<int> DeleteByKeyAsync(IEnumerable<TKey> keys)
        {
            string sql = $"delete from {this.TableName} where {this.KeyColName} in @keys";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql = $"update {this.TableName} set {this.LogicDeleteColumn} = 1 where {this.KeyColName} in @keys;";
            }

            return await base.ExecuteAsync(sql, new { keys }, true);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual async Task<int> DeleteByKeyAsync(TKey key)
        {
            string sql = $"delete from {this.TableName} where {this.KeyColName} = @key;";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql = $"update {this.TableName} set {this.LogicDeleteColumn} = 1 where {this.KeyColName} = @key;";
            }

            return await base.ExecuteAsync(sql, new { key }, true);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual async Task<int> CreateAsync(T entity)
        {
            string sql = $"insert into {this.TableName} ( { string.Join(",", this.NoKeyColumnNameDic.Select(p => p.Value)) } )" +
                                 $"values ( {string.Join(",", this.NoKeyColumnNameDic.Select(p => "@" + p.Key))} );SELECT @@identity;";

            return await base.ExecuteScalarAsync<int>(sql, entity, true);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        public virtual async Task<int> CreateAsync(IEnumerable<T> List)
        {
            string sql = $"insert into {this.TableName} ( { string.Join(",", this.NoKeyColumnNameDic.Select(p => p.Value)) } )" +
                                  $"values ( {string.Join(",", this.NoKeyColumnNameDic.Select(p => "@" + p.Key))} );";

            return await base.ExecuteAsync(sql, List, true);
        }

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} ";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql += $" where {this.LogicDeleteColumn } <> 1 ";
            }

            return await base.QueryAsync<T>(sql);
        }

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <param name="connectionString">链接字符串</param>
        /// <returns></returns>
        public virtual async Task<bool> UpdateAsync(T entity)
        {
            string sql = $" update {this.TableName} set {  string.Join(",", this.NoKeyColumnNameDic.Select(p => $"{p.Value} = @{p.Key}")) }  where {this.KeyColName} = @{this.KeyCate}  ";
            return await base.ExecuteAsync(sql, entity, true) > 0;
        }

        /// <summary>
        /// 修改实体集合
        /// </summary>
        /// <param name="EntityList">要修改的实体</param>
        /// <returns></returns>
        public virtual async Task<bool> UpdateAsync(IEnumerable<T> EntityList)
        {
            string sql = $" update {this.TableName} set {  string.Join(",", this.NoKeyColumnNameDic.Select(p => $"{p.Value} = @{p.Key}")) }  where {this.KeyColName} = @{this.KeyCate}  ";
            return await base.ExecuteAsync(sql, EntityList, true) > 0;
        }

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual async Task<T> GetByKeyAsync(TKey keys)
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where {this.KeyColName} = @keys ";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql += $" and {this.LogicDeleteColumn } <> 1 ";
            }

            return await base.QueryFirstOrDefaultAsync<T>(sql, new { keys });
        }

        #endregion

        #region 私有

        private static object _lock = new object();

        /// <summary>
        /// 获取类型对应的表名
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string GetTableName()
        {
            Type type = typeof(T);
            var result = type.Name;

            var attri = type.GetCustomAttributes(true).Where(p => p.GetType() == typeof(TableInfoAttribute));
            if (attri.Any())
            {
                result = (attri.First() as TableInfoAttribute).Name;
            }

            return result;
        }

        /// <summary>
        /// 获取属性与字段的对应关系
        /// </summary>
        /// <returns></returns>
        private Dictionary<string, string> GetColumnNameList(ref string keyname, ref string logicDelete)
        {
            Dictionary<string, string> keyValues = new Dictionary<string, string>();
            var type = typeof(T);

            foreach (var p in type.GetProperties())
            {

                var _type = (ColumnInfoAttribute)Attribute.GetCustomAttribute(p, typeof(ColumnInfoAttribute));

                var _isIgnore = (IgnoreAttribute)Attribute.GetCustomAttribute(p, typeof(IgnoreAttribute));
                var columnName = p.Name;

                if (_type != null)
                {
                    columnName = _type.Name;
                }
                var _keyType = (KeyInfoAttribute)Attribute.GetCustomAttribute(p, typeof(KeyInfoAttribute));

                if (_keyType != null)
                {
                    var _keyName = _keyType.Name;
                    columnName = (_keyName ?? p.Name).ToLower();
                    keyname = p.Name.ToLower();
                }

                var _logicDelete = (LogicDeleteAttribute)Attribute.GetCustomAttribute(p, typeof(LogicDeleteAttribute));

                if (_logicDelete != null)
                {
                    logicDelete = columnName;
                }

                var cateName = p.Name;
                if (!keyValues.ContainsKey(cateName) && _isIgnore == null)
                {
                    keyValues.Add(cateName.ToLower(), columnName.ToLower());
                }
            }

            return keyValues;
        }

        /// <summary>
        /// 获取基本信息
        /// </summary>
        /// <returns></returns>
        private TableBaseInfo GetTableBaseInfo()
        {
            Type type = typeof(T);
            if (ModelToTableMap.ModelTableMap.ContainsKey(type))
            {
                return ModelToTableMap.ModelTableMap[type];
            }
            else
            {
                lock (_lock)
                {
                    if (ModelToTableMap.ModelTableMap.ContainsKey(type))
                    {
                        return ModelToTableMap.ModelTableMap[type];
                    }
                    else
                    {
                        var tableName = this.GetTableName();

                        var keyCate = string.Empty;
                        var logicDelete = string.Empty;

                        var columnList = this.GetColumnNameList(ref keyCate, ref logicDelete);
                        var keyColName = columnList.ContainsKey(keyCate) ? columnList[keyCate] : "id";
                        var noKeyColumnNameDic = columnList.Where(p => p.Key.ToLower() != keyCate).Select(p => new { key = p.Key, va = p.Value }).ToDictionary(p => p.key, v => v.va);
                        var result = new TableBaseInfo
                        {
                            TableName = tableName,
                            ColumnNameDic = columnList,
                            KeyCate = keyCate,
                            KeyColName = keyColName,
                            NoKeyColumnNameDic = noKeyColumnNameDic,
                            LogicDeleteColumn = logicDelete
                        };
                        ModelToTableMap.ModelTableMap.TryAdd(type, result);
                        return result;
                    }
                }
            }
        }
        #endregion

        #region sql

        /// <summary>
        /// 查询全部sql
        /// </summary>
        /// <returns></returns>
        protected virtual string QuerySql()
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where 1 = 1  ";

            if (!string.IsNullOrWhiteSpace(this.LogicDeleteColumn))
            {
                sql += $" and {this.LogicDeleteColumn } <> 1 ";
            }
            return sql;
        }

        /// <summary>
        /// 更新sql
        /// </summary>
        /// <returns></returns>
        protected virtual string UpdateSql()
        {
            string sql = $" update {this.TableName} set {  string.Join(",", this.NoKeyColumnNameDic.Select(p => $"{p.Value} = @{p.Key}")) }  where {this.KeyColName} = @{this.KeyCate}  ";
            return sql;
        }

        #endregion
    }
}
