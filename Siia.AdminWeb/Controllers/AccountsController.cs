using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using Renci.SshNet.Security;
using Siia.Common;
using Siia.IService;
using Siia.Model.Infrastructure;
using Siia.Model.SysConfig.Accounts;
using Siia.RedisCache;
using System;
using System.DrawingCore.Imaging;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Siia.AdminWeb.Controllers
{
    /// <summary>
    /// 登录
    /// </summary>
    [AllowAnonymous]
    public class AccountsController : Controller
    {
        private readonly IAccountsService accountsService;
        private readonly IMemoryCache _cache;

        public AccountsController(IAccountsService accountsService, IMemoryCache cache)
        {
            this.accountsService = accountsService;
            _cache = cache;
        }

        /// <summary>
        /// 登陆页
        /// </summary>
        /// <returns></returns>
        [HttpGet("/login")]
        [HttpGet("/accounts/login")]
        [HttpGet("/Admin/login.aspx")]
        public IActionResult Login()
        {
            ViewBag.IsDebug = DebugHelp.IsDebug;
            HttpContext.Response.Cookies.Append(WebConfig.VerCodeCookiesTickes, EncryptionHelp.Encrypt(WebConfig.VerCodeCookiesTickes + Guid.NewGuid().ToString()));
            return View();
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("用户登录")]
        public async Task<JsonResult> UserLogin(AccountsLogin view)
        {
            RespondInfo response = new RespondInfo();
            if (!DebugHelp.IsDebug)
            {
                if (string.IsNullOrEmpty(view?.VerCode))
                {
                    response.Status = false;
                    response.Message = "请填写验证码";
                    return Json(response);
                }
                var key = EncryptionHelp.Decrypt(HttpContext.Request.Cookies[WebConfig.VerCodeCookiesTickes] ?? Guid.NewGuid().ToString());
                _cache.TryGetValue(key, out string code);
                if (string.IsNullOrWhiteSpace(code))
                {
                    response.Status = false;
                    response.Message = "验证码过期，请重试！";
                    return Json(response);
                }
                if (view.VerCode.ToLower() != (code ?? "").ToLower())
                {
                    response.Status = false;
                    response.Message = "验证码错误";
                    return Json(response);
                }
            }
            var _result = await accountsService.UserLogin(view.UserName, view.Password);
            if (_result == null || !(_result.Status ?? false))
            {
                response.Status = false;
                response.Message = _result.Message ?? "账号密码不正确";
                return Json(response);
            }

            var token = "token_" + Guid.NewGuid().ToString() + "_" + string.Join('_', _result.Data.RoleIdList.Select(c => c));
            _cache.Set(token, JsonConvert.SerializeObject(_result), new TimeSpan(WebConfig.USER_LOGIN_HOUR_TIME_SPAN, 1, 0));            
            //用户标识
            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
            identity.AddClaim(new Claim(ClaimTypes.Sid, _result.Data.Id.ToString(), ClaimValueTypes.Integer32, ClaimsIdentity.DefaultIssuer));
            identity.AddClaim(new Claim(ClaimTypes.Name, _result.Data.UserName, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));
            identity.AddClaim(new Claim(WebConfig.TOKEN_KEY, token, ClaimValueTypes.String, ClaimsIdentity.DefaultIssuer));
            var _ClaimsPrincipal = new ClaimsPrincipal(identity);
            var _expires = new DateTimeOffset(DateTime.Now.AddHours(WebConfig.USER_LOGIN_HOUR_TIME_SPAN).AddMinutes(1));
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, _ClaimsPrincipal, new AuthenticationProperties { ExpiresUtc = _expires });
            HttpContext.Response.Cookies.Append(WebConfig.SYSTEM_NAME, EncryptionHelp.Encrypt(JsonConvert.SerializeObject(_result.Data)), new CookieOptions { Expires = _expires });
            //清除验证码
            HttpContext.Response.Cookies.Delete(WebConfig.VerCodeCookiesTickes);
            var _req = HttpContext.Request;
            var AbsoluteUri = _req.Scheme + "://" + _req.Host + _req.PathBase + _req.Path + _req.QueryString;
            response.Status = true;
            response.Message = "登录成功";
            return Json(response);
        }

        /// <summary>
        /// 退出
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            var _token = HttpContext.User.Claims.SingleOrDefault(s => s.Type == WebConfig.TOKEN_KEY)?.Value;
            _cache.Remove(_token);
            HttpContext.Response.Cookies.Delete(WebConfig.SYSTEM_NAME);
            return RedirectToAction("login");
        }

        [HttpGet("account/AccessDenied")]
        public IActionResult AccessDenied()
        {
            return RedirectToAction("Logout");
        }

        /// <summary>
        /// 错误页面
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public IActionResult ErrorPage(string code)
        {
            ViewBag.Code = code;
            return View();
        }

        /// <summary>  
        /// 字母验证码  
        /// </summary>  
        /// <returns></returns>  
        [HttpGet]
        public IActionResult VerifyCode()
        {
            string code = VerifyCodeHelper.GetSingleObj().CreateVerifyCode(VerifyCodeHelper.VerifyCodeType.MixVerifyCode);
            var bitmap = VerifyCodeHelper.GetSingleObj().CreateBitmapByImgVerifyCode(code, 80, 20);
            MemoryStream stream = new MemoryStream();
            bitmap.Save(stream, ImageFormat.Png);
            var _key = EncryptionHelp.Decrypt(HttpContext.Request.Cookies[WebConfig.VerCodeCookiesTickes] ?? Guid.NewGuid().ToString());
            _cache.Set(_key, code, new TimeSpan(0, 1, 0));
            return File(stream.ToArray(), "image/png");
        }
    }
}