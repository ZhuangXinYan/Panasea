using Microsoft.Extensions.Configuration;
using Siia.Model.Infrastructure;
using Siia.Model.SiiaInterFace;
using Siia.Model.SiiaInterFace.Infrastructure;
using Siia.RedisCache;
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
    public class SiiaInterService : ISiiaInterService
    {
        #region IOC

        private readonly IHttpClientService httpClientService;
        private readonly IRedisService redisService;
        private readonly IConfiguration configuration;

        private SiiaInterConfig siiaInterConfig { get; set; }

        public SiiaInterService(IHttpClientService httpClientService, IRedisService redisService, IConfiguration configuration)
        {
            this.httpClientService = httpClientService;
            this.redisService = redisService;
            this.configuration = configuration;

            var _siiaInterConfig = new SiiaInterConfig();
            this.configuration.GetSection("InterfaceConfig").Bind(_siiaInterConfig);

            this.siiaInterConfig = _siiaInterConfig;
        }

        #endregion

        #region Token

        /// <summary>
        /// 获取驰亚蜂铃接口token
        /// </summary>
        /// <returns></returns>
        private async Task<FLSiiaToken> GetSiiaTokeByCache()
        {
            return await this.redisService.StringGetAsync(RedisKeyConfig.SIIA_FLINTERFACE_TOKEN_CACHE_KEY, TimeSpan.FromSeconds(WebConfig.SIIA_INTERFACE_TOKEN_EXPIRY_TIME_SPAN), async () => await this.GetSiiaToken());
        }

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        private async Task<FLSiiaToken> GetSiiaToken()
        {
            FLAuthRequest request = new FLAuthRequest
            {
                appId = siiaInterConfig?.appId,
                secret = siiaInterConfig?.secret
            };

            var res = await this.httpClientService.PostReponse<FLAuthRequest, FLSiiaToken>(siiaInterConfig.Base_Url + "api/auth/token", request);

            return res;
        }

        #endregion

        #region GET

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public async Task<TRespond> GetAsync<TRespond>(string Url, ModuleEnum? module) where TRespond : IBaseRespond
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = await this.GetSiiaTokeByCache();

            return await this.httpClientService.GetReponse<TRespond>(new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = new Dictionary<string, string>() { { "Authorization", $"Bearer {token?.result.accessToken}" } }
            });
        }

        /// <summary>
        /// Get方法
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="Url"></param>
        /// <returns></returns>
        public async Task<TRespond> GetAsync<TRespond>(string Url) where TRespond : IBaseRespond
        {
            return await this.GetAsync<TRespond>(Url, null);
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
        public async Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request, ModuleEnum? module) where TRespond : IBaseRespond
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = await this.GetSiiaTokeByCache();

            return await this.httpClientService.PostReponse<TRequest, TRespond>(request, new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = new Dictionary<string, string>() { { "Authorization", $"Bearer {token?.result.accessToken}" } }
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
        public async Task<TRespond> PostAsync<TRequest, TRespond>(string Url, TRequest request) where TRespond : IBaseRespond
        {
            return await this.PostAsync<TRequest, TRespond>(Url, request, ModuleEnum.Message);
        }

        /// <summary>
        /// POST  binary
        /// </summary>
        /// <typeparam name="TRespond"></typeparam>
        /// <param name="_url"></param>
        /// <param name="Dic"></param>
        /// <param name="module"></param>
        /// <returns></returns>
        public async Task<TRespond> PostAsync<TRespond>(string Url, Dictionary<string, UploadFileTO> Dic, ModuleEnum? module) where TRespond : IBaseRespond
        {
            var _url = this.siiaInterConfig.Base_Url + Url;
            var token = await this.GetSiiaTokeByCache();

            return await this.httpClientService.PostBinaryReponse<TRespond>(new RequsetSetting
            {
                Address = _url,
                Module = module?.ToString(),
                HeadDic = new Dictionary<string, string>() { { "Authorization", $"Bearer {token?.result.accessToken}" } }
            }, Dic);
        }

        #endregion

    }
}
