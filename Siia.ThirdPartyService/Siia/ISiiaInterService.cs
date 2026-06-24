using Siia.Model.SiiaInterFace;
using Siia.ThirdPartyService.HttpUtility;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.Siia
{
    /// <summary>
    /// 调用驰亚的蜂铃接口
    /// </summary>
    public interface ISiiaInterService
    {
        #region GET

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        Task<TRespond> GetAsync<TRespond>(string Url, ModuleEnum? module) where TRespond : IBaseRespond;

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <returns></returns>
        Task<TRespond> GetAsync<TRespond>(string Url) where TRespond : IBaseRespond;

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
        Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IBaseRespond;

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <returns></returns>
        Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request) where TRespond : IBaseRespond;

        /// <summary>
        /// POST  binary
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="_url"></param>
        /// <param name="Dic"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        Task<TRespond> PostAsync<TRespond>(string Url, Dictionary<string, UploadFileTO> Dic, ModuleEnum? module) where TRespond : IBaseRespond;

        #endregion
    }
}
