using Siia.WindowsServices.Extensions.FL;
using Siia.WindowsServices.Extensions.FL.Dto;
using Siia.WindowsServices.Extensions.VM.Dto;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.VM
{
    public class TokenManager : ITokenManager
    {
        private readonly AuthConfig _config;
        private readonly ILogger _logger;
        private readonly IMemoryCache _cache;
        private readonly IHttpManager httpManager;

        public TokenManager(AuthConfig config, ILogger<TokenManager> logger, IMemoryCache cache, IHttpManager httpManager)
        {
            _config = config;
            _logger = logger;
            _cache = cache;
            this.httpManager = httpManager;
        }

        #region 用户名密码认证
        public async Task<TokenResponseDto> GetUPDTokenAsync(string userName = null, string password = null)
        {
            return await InitUPDTokenAsync(userName, password);
        }       

        public async Task<TokenResponseDto> GetCacheUPDTokenAsync(string userName = null, string password = null)
        {
            return await _cache.GetOrCreateAsync(WebConfig.CacheUPDTokenKey, async cacheEntry =>
            {
                var token = await InitUPDTokenAsync(userName, password); 
                if (token != null) cacheEntry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(token.expires_in - 300);
                return token;
            });          
        }

        /// <summary>
        /// 用户名密码认证
        /// </summary>
        /// <returns></returns>
        private async Task<TokenResponseDto> InitUPDTokenAsync(string userName = null, string password = null)
        {
            var dic = new Dictionary<string, string> {
                    {"grant_type", "password" },
                    {"client_id", "ro.client" },
                    {"client_secret", "secret" },
                    {"password", password ?? _config.password},
                    {"username", userName ?? _config.username },
                    {"customer_code", _config.customerCode },
                };
            return await httpManager.CallServiceAsync<TokenResponseDto>(dic, _config.authorizeUri + "/connect/token");
        }
        #endregion

        #region 客户端认证
        public async Task<TokenResponseDto> GetClientTokenAsync()
        {
            return await InitClientTokenAsync();
        }

        public async Task<TokenResponseDto> GetCacheClientTokenAsync()
        {
            return await _cache.GetOrCreateAsync(WebConfig.CacheClientTokenKey, async cacheEntry =>
            {
                var token = await InitClientTokenAsync();
                if (token != null) cacheEntry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(token.expires_in - 300);
                return token;
            });
        }

        private async Task<TokenResponseDto> InitClientTokenAsync()
        {
            var dic = new Dictionary<string, string> {
                {"grant_type", "client_credentials" },
                {"client_id", _config.client_id },
                {"client_secret", _config.client_secret },
            };
            return await httpManager.CallServiceAsync<TokenResponseDto>(dic, _config.authorizeUri + "/connect/token");
        }
        #endregion

        #region 用户信息
        public async Task<AuthUserInfoResponseDto> GetUserInfoAsync(string token)
        {
            return await httpManager.CallServiceAsync<AuthUserInfoResponseDto>(_config.authorizeUri + "/connect/userinfo", token);
        }
        #endregion


        #region 蜂铃
        /// <summary>
        /// 开放平台认证
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLTokenResponseDto> GetCacheOpenPlatformTokenAsync()
        {
            return await _cache.GetOrCreateAsync(WebConfig.CacheOpenPlatformTokenKey, async cacheEntry =>
            {
                var token = await InitOpenPlatformTokenAsync();
                if (token != null) cacheEntry.AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(token.expiresIn - 300);
                return token;
            });
        }

        public async Task<FLTokenResponseDto> InitOpenPlatformTokenAsync()
        {
            var request = new FLTokenRequestDto {
                appId = _config.appId,
                secret = _config.appSecret
            };
            var response = await httpManager.CallServiceAsync<FLResult<FLTokenResponseDto>, FLTokenRequestDto>(request, _config.openplatform + "auth/token");
            if (response == null) throw new Exception("认证接口无响应");
            if (!response.isSuccess) throw new Exception("认证失败，" + response.message);
            return response.result;
        }
        #endregion
    }
}
