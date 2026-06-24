using Siia.AutofacIoc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.RedisCache
{
    /// <summary>
    /// Redis缓存通用服务
    /// </summary>
    public class RedisService : IRedisService, ITransientDependency
    {
        #region IOC

        private readonly IRedisManager redisManager;

        public RedisService(IRedisManager redisManager)
        {
            this.redisManager = redisManager;
        }
        #endregion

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
        public async Task<TModel> StringGetAsync<TModel>(string key, Func<Task<TModel>> func)
        {
            return await this.StringGetAsync(key, TimeSpan.FromSeconds(RedisConfig.REDIS_DEFAULT_TIME_SPEN_SECOND), func);
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsync<TModel>(string key, TimeSpan timeSpan, Func<Task<TModel>> func)
        {
            var result = await this.redisManager.StringGetAsync<TModel>(key);
            if (result != null || func == null)
            {
                return result;
            }

            result = await func.Invoke();
            if (result != null)
            {
                await this.redisManager.StringSetAsync(key, result, timeSpan);
            }

            return result;
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsync<TModel>(string key, DateTime? dateTime, Func<Task<TModel>> func)
        {
            var result = await this.redisManager.StringGetAsync<TModel>(key);
            if (result != null || func == null)
            {
                return result;
            }

            result = await func.Invoke();
            if (result != null)
            {
                await this.redisManager.StringSetAsync(key, result);

                dateTime = dateTime ?? DateTime.Now.AddDays(1).Date;
                await this.redisManager.KeyExpireAsync(key, dateTime.Value);
            }

            return result;
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中 当天有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsyncCurDate<TModel>(string key, Func<Task<TModel>> func)
        {
            return await this.StringGetAsync(key, DateTime.Now.AddDays(1).Date, func);
        }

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
        public async Task<TModel> StringGetAsync<TModel>(string key, TimeSpan timeSpan, Func<TModel> func)
        {
            var result = await this.redisManager.StringGetAsync<TModel>(key);
            if (result != null || func == null)
            {
                return result;
            }

            result = func.Invoke();
            if (result != null)
            {
                await this.redisManager.StringSetAsync(key, result, timeSpan);
            }

            return result;
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsync<TModel>(string key, DateTime? dateTime, Func<TModel> func)
        {
            var result = await this.redisManager.StringGetAsync<TModel>(key);
            if (result != null || func == null)
            {
                return result;
            }

            result = func.Invoke();

            if (result != null)
            {
                await this.redisManager.StringSetAsync(key, result);

                dateTime = dateTime ?? DateTime.Now.AddDays(1).Date;
                await this.redisManager.KeyExpireAsync(key, dateTime.Value);
            }

            return result;
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中，默认时长
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsync<TModel>(string key, Func<TModel> func)
        {
            return await this.StringGetAsync(key, TimeSpan.FromSeconds(RedisConfig.REDIS_DEFAULT_TIME_SPEN_SECOND), func);
        }

        /// <summary>
        /// 获取数据，数据不存在执行委托并把数据加入缓存中 当天有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> StringGetAsyncCurDate<TModel>(string key, Func<TModel> func)
        {
            return await this.StringGetAsync(key, DateTime.Now.AddDays(1).Date, func);
        }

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
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, Func<Task<TModel>> func)
        {
            return await this.HashGetAsync(key, dataKey, TimeSpan.FromSeconds(RedisConfig.REDIS_DEFAULT_TIME_SPEN_SECOND), func);
        }

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, TimeSpan timeSpan, Func<Task<TModel>> func)
        {
            var result = await this.redisManager.HashGeAsync<TModel>(key, dataKey);
            if (result != null || func == null)
            {
                return result;
            }

            result = await func.Invoke();
            if (result != null)
            {
                var isExist = await this.redisManager.KeyExistsAsync(key);
                await this.redisManager.HashSetAsync(key, dataKey, result);
                if (!isExist)
                {
                    await this.redisManager.KeyExpireAsync(key, timeSpan);
                }
            }

            return result;
        }

        /// <summary>
        /// hash获取数据 当日有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsyncCurDate<TModel>(string key, string dataKey, Func<Task<TModel>> func)
        {
            return await this.HashGetAsync(key, dataKey, dateTime: DateTime.Now.AddDays(1).Date, func);
        }

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="dateTime">失效时间</param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, DateTime? dateTime, Func<Task<TModel>> func)
        {
            var result = await this.redisManager.HashGeAsync<TModel>(key, dataKey);
            if (result != null || func == null)
            {
                return result;
            }

            result = await func.Invoke();
            if (result != null)
            {
                var isExist = await this.redisManager.KeyExistsAsync(key);
                await this.redisManager.HashSetAsync(key, dataKey, result);
                if (!isExist)
                {
                    dateTime = dateTime ?? DateTime.Now.AddDays(1).Date;
                    await this.redisManager.KeyExpireAsync(key, dateTime.Value);
                }
            }

            return result;
        }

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
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, Func<TModel> func)
        {
            return await this.HashGetAsync(key, dataKey, TimeSpan.FromSeconds(RedisConfig.REDIS_DEFAULT_TIME_SPEN_SECOND), func);
        }

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="timeSpan"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, TimeSpan timeSpan, Func<TModel> func)
        {
            var result = await this.redisManager.HashGeAsync<TModel>(key, dataKey);
            if (result != null || func == null)
            {
                return result;
            }

            result = func.Invoke();
            if (result != null)
            {
                var isExist = await this.redisManager.KeyExistsAsync(key);
                await this.redisManager.HashSetAsync(key, dataKey, result);
                if (!isExist)
                {
                    await this.redisManager.KeyExpireAsync(key, timeSpan);
                }
            }

            return result;
        }

        /// <summary>
        /// hash获取数据 当日有效
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsyncCurDate<TModel>(string key, string dataKey, Func<TModel> func)
        {
            return await this.HashGetAsync(key, dataKey, dateTime: DateTime.Now.AddDays(1).Date, func);
        }

        /// <summary>
        /// hash获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="dateTime"></param>
        /// <param name="func"></param>
        /// <returns></returns>
        public async Task<TModel> HashGetAsync<TModel>(string key, string dataKey, DateTime? dateTime, Func<TModel> func)
        {
            var result = await this.redisManager.HashGeAsync<TModel>(key, dataKey);
            if (result != null || func == null)
            {
                return result;
            }

            result = func.Invoke();
            if (result != null)
            {
                var isExist = await this.redisManager.KeyExistsAsync(key);
                await this.redisManager.HashSetAsync(key, dataKey, result);
                if (!isExist)
                {
                    dateTime ??= DateTime.Now.AddDays(1).Date;
                    await this.redisManager.KeyExpireAsync(key, dateTime.Value);
                }
            }

            return result;
        }

        #endregion

        /// <summary>
        /// 获取数据
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<IEnumerable<TModel>> GetHashList<TModel>(string key)
        {
            return await this.redisManager.HashKeysAsync<TModel>(key);
        }

        #endregion

        #region list

        /// <summary>
        /// 移除指定ListId的内部List的值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public async Task<long> ListRemoveAsync<T>(string key, T value)
        {
            return await this.redisManager.ListLeftPushAsync<T>(key, value);
        }

        /// <summary>
        /// 获取指定key的List
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<T>> ListRangeAsync<T>(string key)
        {
            return await this.redisManager.ListRangeAsync<T>(key);
        }

        /// <summary>
        /// 入队
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public async Task<long> ListRightPushAsync<T>(string key, T value)
        {
            return await this.redisManager.ListRightPushAsync<T>(key, value);

        }

        /// <summary>
        /// 出队
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<T> ListRightPopAsync<T>(string key)
        {
            return await this.redisManager.ListRightPopAsync<T>(key);
        }

        /// <summary>
        /// 入栈
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public async Task<long> ListLeftPushAsync<T>(string key, T value)
        {
            return await this.redisManager.ListLeftPushAsync<T>(key, value);
        }

        /// <summary>
        /// 出栈
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<T> ListLeftPopAsync<T>(string key)
        {
            return await this.redisManager.ListLeftPopAsync<T>(key);
        }

        /// <summary>
        /// 获取集合中的数量
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<long> ListLengthAsync(string key)
        {
            return await this.redisManager.ListLengthAsync(key);
        }

        #endregion

        #region key

        /// <summary>
        /// 移除hash中的某值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <returns></returns>
        public async Task<bool> HashDeleteAsync(string key, string dataKey)
        {
            return await this.redisManager.HashDeleteAsync(key, dataKey);
        }

        /// <summary>
        /// 移除hash中的多个值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKeys"></param>
        /// <returns></returns>
        public async Task<long> HashDeleteAsync(string key, IEnumerable<string> dataKeys)
        {
            return await this.redisManager.HashDeleteAsync(key, dataKeys);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task KeyDeleteAsync(string key)
        {
            await this.redisManager.KeyDeleteAsync(key);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task KeyDeleteAsync(IEnumerable<string> key)
        {
            await this.redisManager.KeyDeleteAsync(key?.ToList());
        }

        /// <summary>
        /// 设置失效
        /// </summary>
        /// <param name="key"></param>
        /// <param name="timeSpan"></param>
        /// <returns></returns>
        public async Task KeyExpireAsync(string key, TimeSpan timeSpan)
        {
            await this.redisManager.KeyExpireAsync(key, timeSpan);
        }

        /// <summary>
        /// 设置失效
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public async Task KeyExpireAsync(string key, DateTime dateTime)
        {
            await this.redisManager.KeyExpireAsync(key, dateTime);
        }

        #endregion

        #region lock

        /// <summary>
        /// Extends a lock, if the token value is correct.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        public async Task<bool> LockExtendAsync<TValue>(string key, TValue value, TimeSpan expiry)
        {
            return await this.redisManager.LockExtendAsync<TValue>(key, value, expiry);
        }

        /// <summary>
        ///  Queries the token held against a lock.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<TResult> LockQueryAsync<TResult>(string key)
        {
            return await this.redisManager.LockQueryAsync<TResult>(key);
        }

        /// <summary>
        ///   Releases a lock, if the token value is correct.
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task<bool> LockReleaseAsync<TModel>(string key, TModel value)
        {
            return await this.redisManager.LockReleaseAsync<TModel>(key, value);
        }

        /// <summary>
        /// Takes a lock (specifying a token value) if it is not already taken.
        /// </summary>
        /// <typeparam name="TModel"></typeparam>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="expiry"></param>
        /// <returns></returns>
        public async Task<bool> LockTakeAsync<TModel>(string key, TModel value, TimeSpan expiry)
        {
            return await this.redisManager.LockTakeAsync<TModel>(key, value, expiry);
        }

        #endregion

        #region 自增 自减

        #region string

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        public async Task<double> StringIncrementAsync(string key, Func<Task<double?>> func, double val = 1)
        {
            if (!await this.redisManager.KeyExistsAsync(key))
            {
                await this.StringGetAsyncCurDate(key, async () => { return (await func?.Invoke()) ?? (double?)0; });
            }
            return await this.redisManager.StringIncrementAsync(key, val);
        }

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        public async Task<double> StringDecrementAsync(string key, Func<Task<double?>> func, double val = 1)
        {
            if (!await this.redisManager.KeyExistsAsync(key))
            {
                await this.StringGetAsyncCurDate(key, async () => { return (await func?.Invoke()) ?? (double?)0; });
            }
            return await this.redisManager.StringDecrementAsync(key, val);
        }

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        public async Task<long> StringIncrementAsync(string key, Func<Task<long?>> func, long val = 1)
        {
            if (!await this.redisManager.KeyExistsAsync(key))
            {
                await this.StringGetAsyncCurDate(key, async () => { return (await func?.Invoke()) ?? (long?)0; });
            }
            return await this.redisManager.StringIncrementAsync(key, val);
        }

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        public async Task<long> StringDecrementAsync(string key, Func<Task<long?>> func, long val = 1)
        {
            if (!await this.redisManager.KeyExistsAsync(key))
            {
                await this.StringGetAsyncCurDate(key, async () => { return (await func?.Invoke()) ?? (long?)0; });
            }
            return await this.redisManager.StringDecrementAsync(key, val);
        }

        #endregion

        #region hash

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        public async Task<long> HashIncrementAsync(string key, string dataKey, Func<Task<long?>> func, long val = 1)
        {
            if (!await this.redisManager.HashExistsAsync(key, dataKey))
            {
                await this.HashGetAsyncCurDate(key, dataKey, async () => { return (await func?.Invoke()) ?? (long?)0; });
            }
            return await this.redisManager.HashIncrementAsync(key, dataKey, val);
        }

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        public async Task<long> HashDecrementAsync(string key, string dataKey, Func<Task<long?>> func, long val = 1)
        {
            if (!await this.redisManager.HashExistsAsync(key, dataKey))
            {
                await this.HashGetAsyncCurDate(key, dataKey, async () => { return (await func?.Invoke()) ?? (long?)0; });
            }
            return await this.redisManager.HashDecrementAsync(key, dataKey, val);
        }

        /// <summary>
        /// 为数字增长val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>增长后的值</returns>
        public async Task<double> HashIncrementAsync(string key, string dataKey, Func<Task<double?>> func, double val = 1)
        {
            if (!await this.redisManager.HashExistsAsync(key, dataKey))
            {
                await this.HashGetAsyncCurDate(key, dataKey, async () => { return (await func?.Invoke()) ?? (double?)0; });
            }
            return await this.redisManager.HashIncrementAsync(key, dataKey, val);
        }

        /// <summary>
        /// 为数字减少val
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dataKey"></param>
        /// <param name="val">可以为负</param>
        /// <returns>减少后的值</returns>
        public async Task<double> HashDecrementAsync(string key, string dataKey, Func<Task<double?>> func, double val = 1)
        {
            if (!await this.redisManager.HashExistsAsync(key, dataKey))
            {
                await this.HashGetAsyncCurDate(key, dataKey, async () => { return (await func?.Invoke()) ?? (double?)0; });
            }
            return await this.redisManager.HashIncrementAsync(key, dataKey, val);
        }

        #endregion

        #endregion
    }
}
