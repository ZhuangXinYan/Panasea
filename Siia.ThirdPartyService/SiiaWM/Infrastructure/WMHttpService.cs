using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Model.SiiaInterFace;
using Siia.Model.WMModel;
using Siia.Model.WMModel.Infrastructure;
using Siia.RedisCache;
using Siia.ThirdPartyService.HttpUtility;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.SiiaWM
{
    public class WMHttpService : IWMHttpService, AutofacIoc.ITransientDependency
    {
        #region IOC

        private readonly IHttpClientService httpClientService;
        private readonly IRedisService redisService;
        private readonly ILogger<WMHttpService> _logger;
        private SiiaInterUserConfig siiaInterConfig { get; set; }

        public WMHttpService(
            IRedisService redisService,
            ILogger<WMHttpService> _logger,
            IHttpClientService httpClientService
            )
        {
            this.redisService = redisService;
            this._logger = _logger;
            this.httpClientService = httpClientService;
            this.siiaInterConfig = SiiaInterConfigOP.config;
        }

        #endregion

        #region TOKEN

        #region Token

        /// <summary>
        /// 获取驰亚蜂铃接口token
        /// </summary>
        /// <returns></returns>
        private async Task<SiiaToken> GetSiiaTokeByCache()
        {
            return await this.redisService.StringGetAsync(WebConfig.SIIA_WM_INTERFACE_TOKEN_KEY, TimeSpan.FromSeconds(WebConfig.SIIA_INTERFACE_TOKEN_EXPIRY_TIME_SPAN), async () => await this.GetSiiaToken());
        }

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        public async Task<SiiaToken> GetSiiaToken()
        {
            //参数配置
            var dic = new Dictionary<string, string>
            {
                {"client_id", siiaInterConfig?.client_Id},
                {"client_secret", siiaInterConfig?.client_Secret}
            };

            if (siiaInterConfig.grant_type == "password")
            {
                dic.Add("grant_type", siiaInterConfig.grant_type);
                dic.Add("username", siiaInterConfig.UserName);
                dic.Add("password", siiaInterConfig.Password);
                dic.Add("customer_code", siiaInterConfig.CustomCode);
            }
            else if (siiaInterConfig.grant_type == "client_credentials")
            {
                dic.Add("grant_type", siiaInterConfig.grant_type);
            }

            var res = await this.httpClientService.PostFormReponse<SiiaToken>(siiaInterConfig.authorizeUri + "/connect/token", dic, ModuleEnum.GetSiiaToken.ToString());

            return res;
        }

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        public async Task<SiiaToken> GetSiiaToken(Dictionary<string, string> dic)
        {
            var res = await this.httpClientService.PostFormReponse<SiiaToken>(siiaInterConfig.authorizeUri + "/connect/token", dic, ModuleEnum.GetSiiaToken.ToString());
            return res;
        }

        #endregion

        #endregion

        #region GET

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <param name="module"></param>
        /// <param name="IsAuth">需要身份认证</param>
        /// <returns></returns>
        public async Task<TRespond> GetAsync<TRespond>(string Url, ModuleEnum? module) where TRespond : IRespond
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.GetReponse<TRespond>(new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = _headDic
            });
        }

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <returns></returns>
        public async Task<TRespond> GetAsync<TRespond>(string Url) where TRespond : IRespond
        {
            return await this.GetAsync<TRespond>(Url, null);
        }

        /// <summary>
        /// Get方法
        /// </summary>
        /// <param name="Url"></param>
        /// <returns></returns>
        public async Task<string> GetAsync(string Url)
        {

            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.GetReponse(new RequsetSetting
            {
                Address = _url,
                HeadDic = _headDic
            });
        }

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
        public async Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.PostReponse<TRequest, TRespond>(request, new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = _headDic
            });
        }

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        public async Task<TRespond> PostAsync<TRequest, TRespond>(string Url, IEnumerable<TRequest> request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.PostReponse<IEnumerable<TRequest>, TRespond>(request, new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = _headDic
            });
        }

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <param name="module">模块</param>
        /// <returns></returns>
        public async Task<TRespond> VMPostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.PostReponse<TRequest, TRespond>(request, new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = _headDic
            });
        }

        /// <summary>
        /// POST
        /// </summary>
        /// <typeparam name="TRequest">请求参数类型</typeparam>
        /// <typeparam name="TRespond">返回类型</typeparam>
        /// <param name="Url">地址</param>
        /// <param name="request">参数</param>
        /// <returns></returns>
        public async Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request) where TRespond : IRespond where TRequest : IRequest
        {
            return await this.PostAsync<TRequest, TRespond>(Url, request, ModuleEnum.Common);
        }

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
        public async Task<TRespond> PutAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IRespond where TRequest : IRequest
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = ((await this.GetSiiaTokeByCache())?.access_token) ?? string.Empty;
            var _headDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(token))
            {
                _headDic.Add("Authorization", $"Bearer {token}");
            }

            return await this.httpClientService.PutReponse<TRequest, TRespond>(request, new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = _headDic
            });
        }

        #endregion

    }
}
