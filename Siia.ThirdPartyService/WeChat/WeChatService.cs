using Siia.Model.Infrastructure;
using Siia.RedisCache;
using Siia.ThirdPartyService.HttpUtility;
using Siia.ThirdPartyService.Model.WeChat;
using System;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.WeChat
{
    public class WeChatService : IWeChatService, AutofacIoc.ITransientDependency
    {
        #region IOC

        private readonly IRedisService redisService;
        private readonly IHttpClientService httpClientService;


        public WeChatService(
            IRedisService redisService,
            IHttpClientService httpClientService
            )
        {
            this.redisService = redisService;
            this.httpClientService = httpClientService;
        }

        #endregion

        #region JSSDK

        #region token

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        private async Task<WXToken> GetTokenByCache()
        {
            return await this.redisService.StringGetAsync(
                WebConfig.WECHAT_TOKEN_CACHE_KEY,
                TimeSpan.FromHours(1),
                async () => await this.httpClientService.GetReponse<WXToken>($"https://api.weixin.qq.com/cgi-bin/token?grant_type=client_credential&appid={WeChatConfig.setting.appid}&secret={WeChatConfig.setting.secret}")
            );
        }

        #endregion

        #region jsticket

        /// <summary>
        /// 获取票据
        /// </summary>
        /// <returns></returns>
        private async Task<jsapiTicketEntity> GetJsticket()
        {
            return await this.redisService.StringGetAsync(
                    WebConfig.WECHAT_TICKET_CACHE_KEY,
                    TimeSpan.FromHours(1),
                    async () => await this.httpClientService.GetReponse<jsapiTicketEntity>($"https://api.weixin.qq.com/cgi-bin/ticket/getticket?access_token={(await this.GetTokenByCache())?.access_token ?? string.Empty}&type=jsapi")
                );
        }

        #endregion

        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private string SHA1(string text)
        {
            byte[] cleanBytes = Encoding.Default.GetBytes(text);
            byte[] hashedBytes = System.Security.Cryptography.SHA1.Create().ComputeHash(cleanBytes);
            return BitConverter.ToString(hashedBytes).Replace("-", "");
        }

        /// <summary>
        /// appid
        /// </summary>
        /// <returns></returns>
        public string GetAppId()
        {
            return WeChatConfig.setting.appid;
        }

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="url"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        public async Task<string> GetSignature(string url, long timestamp)
        {
            string str = $"jsapi_ticket=" + ((await this.GetJsticket())?.ticket ?? string.Empty) + "&noncestr=" + WeChatConfig.setting.appid + "&timestamp=" + timestamp + "&url=" + url;
            string signature = SHA1(str).ToLower();

            return signature;
        }

        #endregion

        /// <summary>
        /// 是否是微信浏览器
        /// </summary>
        /// <returns></returns>
        public bool ISWX(string UserAgent)
        {
            return UserAgent.ToLower().Contains("micromessenger");
        }

        #region 获取openid

        /// <summary>
        ///  对页面是否要用授权 用snsapi_base方式 获取Code Appid是微信应用id
        /// </summary>
        /// <param name="Appid"></param>
        /// <param name="redirect_uri"></param>
        /// <returns></returns>
        public string GetCodeUrl(string redirect_uri)
        {
            var statestr = "STATE";
            return string.Format("https://open.weixin.qq.com/connect/oauth2/authorize?appid={0}&redirect_uri={1}&response_type=code&scope=snsapi_base&state={2}#wechat_redirect", WeChatConfig.setting.appid, redirect_uri, statestr);
        }

        /// <summary>
        /// 用微信回传的Code换取用户的OAuthToken
        /// </summary>
        /// <param name="Code"></param>
        /// <returns></returns>
        private async Task<OAuthToken> GetOAuthToken(string Code)
        {
            string Appid = WeChatConfig.setting.appid;
            string Appsecret = WeChatConfig.setting.secret;

            string url = string.Format("https://api.weixin.qq.com/sns/oauth2/access_token?appid={0}&secret={1}&code={2}&grant_type=authorization_code", Appid, Appsecret, Code);

            return await this.httpClientService.GetReponse<OAuthToken>(new RequsetSetting { Address = url });
        }

        /// <summary>
        /// 用微信回传的Code换取用户的基本信息
        /// </summary>
        /// <param name="Code"></param>
        /// <returns></returns>
        public async Task<WeChatUserInfo> GetWeChatUserInfo(string Code)
        {
            var _token = (await this.GetOAuthToken(Code)) ?? new OAuthToken
            {
                openid = "oVX68t725u2ob9XhFqjYfx8XzJO4",
                access_token = "oVX68t725u2ob9XhFqjYfx8XzJO4",
            };

            return await this.redisService.HashGetAsync(
                WebConfig.USER_INFO_CACHE_KEY,
                _token.openid ?? String.Empty,
                TimeSpan.FromHours(2),
                async () => ((await this.httpClientService.GetReponse<WeChatUserInfo>($"https://api.weixin.qq.com/sns/userinfo?access_token={_token.access_token}&openid={_token.openid}")) ?? new WeChatUserInfo
                {
                    nickname = "李小刀刀",
                    openid = "oVX68t725u2ob9XhFqjYfx8XzJO4",
                    headimgurl = "http://wework.qpic.cn/wwhead/duc2TvpEgSQO4BpE0WZSZ9UY9VL5jnUmztKezicbLoHvGlJ4wQKUOVVyEp8UiaSoicAzBOI0VGjsMk/100"
                }));
        }

        #endregion
    }
}
