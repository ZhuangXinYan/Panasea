using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.RedisCache
{
    /// <summary>
    /// Redis缓存通用服务
    /// </summary>
    public interface IRedisService
    {
        #region string

        #region 异步委托

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中，默认时长
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <param name=""></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, Func<Task<TModel>> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, TimeSpan timeSpan, Func<Task<TModel>> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, DateTime? dateTime, Func<Task<TModel>> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中 当天有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsyncCurDate<TModel>(string key, Func<Task<TModel>> func);

        #endregion

        #region 同步委托

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, TimeSpan timeSpan, Func<TModel> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, DateTime? dateTime, Func<TModel> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中，默认时长
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsync<TModel>(string key, Func<TModel> func);

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中 当天有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> StringGetAsyncCurDate<TModel>(string key, Func<TModel> func);

        #endregion

        #endregion

        #region hash

        #region 异步委托

        /// <summary>
        /// hash获取数据 默认时长
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, Func<Task<TModel>> func);

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, TimeSpan timeSpan, Func<Task<TModel>> func);

        /// <summary>
        /// hash获取数据 当日有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsyncCurDate<TModel>(string key, string dataKey, Func<Task<TModel>> func);

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="dateTime">失效时间</param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, DateTime? dateTime, Func<Task<TModel>> func);

        #endregion

        #region 同步委托

        /// <summary>
        /// hash获取数据 默认时长
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, Func<TModel> func);

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, TimeSpan timeSpan, Func<TModel> func);

        /// <summary>
        /// hash获取数据 当日有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsyncCurDate<TModel>(string key, string dataKey, Func<TModel> func);

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        Task<TModel> HashGetAsync<TModel>(string key, string dataKey, DateTime? dateTime, Func<TModel> func);

        #endregion

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<IEnumerable<TModel>> GetHashList<TModel>(string key);

        #endregion

        #region list

        /// <summary>
        /// 移除指定ListId的内部List的值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        Task<long> ListRemoveAsync<T>(string key, T value);

        /// <summary>
        /// 获取指定key的List
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<List<T>> ListRangeAsync<T>(string key);

        /// <summary>
        /// 入队
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        Task<long> ListRightPushAsync<T>(string key, T value);

        /// <summary>
        /// 出队
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<T> ListRightPopAsync<T>(string key);

        /// <summary>
        /// 入栈
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        Task<long> ListLeftPushAsync<T>(string key, T value);

        /// <summary>
        /// 出栈
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<T> ListLeftPopAsync<T>(string key);

        /// <summary>
        /// 获取集合中的数量
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<long> ListLengthAsync(string key);

        #endregion

        #region key

        /// <summary>
        /// 移除hash中的某值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        Task<bool> HashDeleteAsync(string key, string dataKey);

        /// <summary>
        /// 移除hash中的多个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKeys"></param>
        /// <returns></returns>
        Task<long> HashDeleteAsync(string key, IEnumerable<string> dataKeys);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Task KeyDeleteAsync(string key);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        Task KeyDeleteAsync(IEnumerable<string> key);

        /// <summary>
        /// 设置失效
        /// </summary>
        /// <param name="key"></param>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        Task KeyExpireAsync(string key, TimeSpan timeSpan);

        /// <summary>
        /// 设置失效
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        Task KeyExpireAsync(string key, DateTime dateTime);

        #endregion

        #region lock

        /// <summary>
        /// Extends a lock, if the token value is correct。扩展锁，当key存在，且传入的值与缓存中的一致时，返回true；否则返回false
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        Task<bool> LockExtendAsync<TValue>(string key, TValue value, TimeSpan expiry);

        /// <summary>
        ///  Queries the token held against a lock.查询锁的key在缓存中的值
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        Task<TResult> LockQueryAsync<TResult>(string key);

        /// <summary>
        ///   Releases a lock, if the token value is correct. 释放一个锁， 当值与缓存值一致时， 把reids中对应的key删除，返回true；否则返回false
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        Task<bool> LockReleaseAsync<TModel>(string key, TModel value);

        /// <summary>
        /// Takes a lock (specifying a token value) if it is not already taken.  添加一个锁，如果锁对应的key不存在则返回true， 并且把值加入到缓存中；否则返回false
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        Task<bool> LockTakeAsync<TModel>(string key, TModel value, TimeSpan expiry);

        #endregion

        #region 自增 自减

        #region string

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        Task<double> StringIncrementAsync(string key, Func<Task<double?>> func, double val = 1);

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        Task<double> StringDecrementAsync(string key, Func<Task<double?>> func, double val = 1);

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        Task<long> StringIncrementAsync(string key, Func<Task<long?>> func, long val = 1);

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        Task<long> StringDecrementAsync(string key, Func<Task<long?>> func, long val = 1);

        #endregion

        #region 

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        Task<long> HashIncrementAsync(string key, string dataKey, Func<Task<long?>> func, long val = 1);

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        Task<long> HashDecrementAsync(string key, string dataKey, Func<Task<long?>> func, long val = 1);

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        Task<double> HashIncrementAsync(string key, string dataKey, Func<Task<double?>> func, double val = 1);

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        Task<double> HashDecrementAsync(string key, string dataKey, Func<Task<double?>> func, double val = 1);

        #endregion

        #endregion
    }
}
