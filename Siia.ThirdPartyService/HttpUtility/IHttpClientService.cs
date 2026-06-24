using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.HttpUtility
{

    public interface IHttpClientService
    {
        /// <summary>
        /// 公用PUT请求方法，使用json格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        Task<TResult> PutReponse<TRequest, TResult>(TRequest request, RequsetSetting setting);

        /// <summary>
        /// POST请求方法，使用json格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        Task<TResult> PostReponse<TRequest, TResult>(TRequest request, RequsetSetting setting);

        /// <summary>
        /// POST请求方法，使用json格式请求接口
        /// </summary>
        /// <typeparam name="TRequest"></typeparam>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="UrlAddress"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<TResult> PostReponse<TRequest, TResult>(string UrlAddress, TRequest request);

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        Task<TResult> PostFormReponse<TResult>(RequsetSetting setting, Dictionary<string, string> FormDic);

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        Task<TResult> PostFormReponse<TResult>(string UrlAddress, Dictionary<string, string> FormDic, string module = null);

        /// <summary>
        /// GET请求方法
        /// </summary>
        /// <param name="setting">基础设置</param>
        /// <returns></returns>
        Task<TResponse> GetReponse<TResponse>(RequsetSetting setting);

        /// <summary>
        /// GET请求方法
        /// </summary>
        /// <param name="setting">基础设置</param>
        /// <returns></returns>
        Task<string> GetReponse(RequsetSetting setting);

        /// <summary>
        /// GET请求方法
        /// </summary>
        /// <param name="UrlAddress"></param>
        /// <returns></returns>
        Task<TResponse> GetReponse<TResponse>(string UrlAddress);

        /// <summary>
        /// 公用POST请求方法，使用Form格式请求接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="setting"></param>
        /// <returns></returns>
        Task<TResult> PostBinaryReponse<TResult>(RequsetSetting setting, Dictionary<string, UploadFileTO> Dic);
    }
}
