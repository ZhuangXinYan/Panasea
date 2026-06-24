using Siia.Model.SiiaInterFace;
using System.Collections.Generic;
using System.Threading.Tasks;
using Siia.Model.WMModel.Infrastructure;

namespace Siia.ThirdPartyService.SiiaWM
{
    public interface IWMHttpService
    {

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        Task<SiiaToken> GetSiiaToken();

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        Task<SiiaToken> GetSiiaToken(Dictionary<string,string> dic);

        #region GET

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <param name="module"></param>
        /// <param name="IsAuth">需要身份认证</param>
        /// <returns></returns>
        Task<TRespond> GetAsync<TRespond>(string Url, ModuleEnum? module) where TRespond : IRespond;

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <returns></returns>
        Task<TRespond> GetAsync<TRespond>(string Url) where TRespond : IRespond;

        /// <summary>
        /// Get方法
        /// </summary>
        /// <param name="Url"></param>
        /// <returns></returns>
        Task<string> GetAsync(string Url);

        #endregion

        #region POST

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest;

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        Task<TRespond> PostAsync<TRequest, TRespond>(string Url, IEnumerable<TRequest> request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest;

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        Task<TRespond> VMPostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest;

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <returns></returns>
        Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request) where TRespond : IRespond where TRequest : IRequest;

        #endregion

        #region PUT

        /// <su0mmary>
        /// PUT
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        Task<TRespond> PutAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest;

        #endregion


    }
}
