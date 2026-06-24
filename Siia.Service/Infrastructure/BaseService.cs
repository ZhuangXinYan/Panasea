using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Siia.DataCore.DataModel.BaseModel;
using Siia.IRepository.Infrastructure;
using Siia.IService.Infrastructure;
using Siia.RedisCache;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siia.Service.Infrastructure
{
    /// <summary>
    /// 基础类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    public class BaseService<T, TKey> : IBaseService<T, TKey> where T : class, IBaseModel<TKey>
    {
        #region 构造函数
        protected virtual IBaseRepository<T, TKey> Repository { get; set; }

        /// <summary>
        /// 构造函数，无当前httpContext
        /// </summary>
        /// <param name="repository"></param>
        public BaseService(IBaseRepository<T, TKey> repository)
        {
            this.Repository = repository ?? throw new ArgumentNullException(nameof(repository));;
        }
       
        #endregion

        #region 基础方法

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual int DeleteByKey(IEnumerable<TKey> keys)
        {
            return this.Repository.DeleteByKey(keys);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual int DeleteByKey(TKey key)
        {
            return this.Repository.DeleteByKey(key);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual int Create(T entity)
        {
            return this.Repository.Create(entity);
        }

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<T> GetAll()
        {
            return this.Repository.GetAll();
        }

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <returns></returns>
        public virtual bool Update(T entity)
        {
            return this.Repository.Update(entity);
        }

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual T GetByKey(TKey keys)
        {
            return this.Repository.GetByKey(keys);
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
            return await this.Repository.DeleteByKeyAsync(keys);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public virtual async Task<int> DeleteByKeyAsync(TKey key)
        {
            return await this.Repository.DeleteByKeyAsync(key);
        }

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual async Task<int> CreateAsync(T entity)
        {
            return await this.Repository.CreateAsync(entity);

        }

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await this.Repository.GetAllAsync();

        }

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <param name="connectionString">链接字符串</param>
        /// <returns></returns>
        public virtual async Task<bool> UpdateAsync(T entity)
        {
            return await this.Repository.UpdateAsync(entity);

        }

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        public virtual async Task<T> GetByKeyAsync(TKey keys)
        {
            return await this.Repository.GetByKeyAsync(keys);
        }

        #endregion

    }
}
