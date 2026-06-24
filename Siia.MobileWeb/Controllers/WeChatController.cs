using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Siia.Common;
using Siia.IService;
using Siia.Model.Infrastructure;
using Siia.RedisCache;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Siia.MobileWeb.Controllers
{
    [AllowAnonymous]
    public class WeChatController : BaseController
    {
        #region IOC

        private readonly IRedisService redisService;
        private readonly ISAConfigService sAConfigService;

        public WeChatController(
            IRedisService redisService,
            ISAConfigService sAConfigService
            )
        {
            this.redisService = redisService;
            this.sAConfigService = sAConfigService;
        }

        #endregion

        /// <summary>
        /// 微信登录
        /// </summary>
        /// <param name="openId">openId</param>
        /// <param name="returnUrl">返回的地址</param>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task<IActionResult> login(string openId = "", string headImgUrl = "", string returnUrl = "")
        {
            if (DebugHelp.IsDebug)
            {
                openId = "oVX68t725u2ob9XhFqjYfx8XzJO4";
            }

            if (!string.IsNullOrEmpty(openId))
            {
                var userInfo = new { phone = "phone", openId };

                #region 写cookies

                var token = "MOBILE_TOKEN_" + Guid.NewGuid().ToString() + "_" + openId;
                await this.redisService.StringGetAsync(token, () => { return JsonConvert.SerializeObject(userInfo); });

                //用户标识
                var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
                identity.AddClaim(new Claim("openid", openId, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));
                identity.AddClaim(new Claim("headImgUrl", headImgUrl, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));
                identity.AddClaim(new Claim("phone", (userInfo?.phone) ?? string.Empty, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));//会员手机号
                identity.AddClaim(new Claim(WebConfig.MOBILE_TOKEN_KEY, token, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));

                var _ClaimsPrincipal = new ClaimsPrincipal(identity);
                var _expires = new DateTimeOffset(DateTime.Now.AddMinutes(15));

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, _ClaimsPrincipal, new AuthenticationProperties { ExpiresUtc = _expires });

                HttpContext.Response.Cookies.Append(WebConfig.MOBILE_TOKEN_KEY, EncryptionHelp.Encrypt(JsonConvert.SerializeObject(userInfo)), new CookieOptions { Expires = _expires });

                #endregion
            }

            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return View();
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        [Route("/logout")]
        [Route("/Account/AccessDenied")]
        public async Task<IActionResult> Logout(string returnUrl = "")
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            var _token = HttpContext.User.Claims.SingleOrDefault(s => s.Type == WebConfig.MOBILE_TOKEN_KEY)?.Value;

            await redisService.KeyDeleteAsync(_token);
            HttpContext.Response.Cookies.Delete(WebConfig.MOBILE_TOKEN_KEY);

            return RedirectToAction("login", new { returnUrl = returnUrl });
        }

        #region private



        #endregion
    }
}
