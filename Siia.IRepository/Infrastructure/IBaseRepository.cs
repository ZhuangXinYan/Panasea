using Siia.DataCore.DataModel.BaseModel;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository.Infrastructure
{
    public interface IBaseRepository<T, TKey> where T : class, IBaseModel<TKey>
    {
        #region 基础方法

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        int DeleteByKey(IEnumerable<TKey> keys);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        int DeleteByKey(TKey key);

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        int Create(T entity);

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        int Create(IEnumerable<T> List);

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        IEnumerable<T> GetAll();

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <returns></returns>
        bool Update(T entity);

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        T GetByKey(TKey keys);

        #endregion

        #region 异步方法

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        Task<int> DeleteByKeyAsync(IEnumerable<TKey> keys);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<int> DeleteByKeyAsync(TKey key);

        /// <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<int> CreateAsync(T entity);

        // <summary>
        /// Dapper 增加
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        Task<int> CreateAsync(IEnumerable<T> List);

        /// <summary>
        /// Dapper获取全部
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// 修改一个实体
        /// </summary>
        /// <param name="entity">要修改的实体</param>
        /// <returns></returns>
        Task<bool> UpdateAsync(T entity);

        /// <summary>
        /// 主键获取一个实体
        /// </summary>
        /// <param name="keys"></param>
        /// <returns></returns>
        Task<T> GetByKeyAsync(TKey keys);

        #endregion

    }
}
