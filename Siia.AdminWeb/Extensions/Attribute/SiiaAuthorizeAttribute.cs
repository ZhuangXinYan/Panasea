using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.RedisCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.AdminWeb
{
    /// <summary>
    /// 身份认证
    /// </summary>
    public class SiiaAuthorizeAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
    {
        private readonly IMemoryCache _cache;

        public SiiaAuthorizeAttribute(IMemoryCache cache)
        {
            _cache = cache;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var isAuthenticated = context.HttpContext.User.Identity.IsAuthenticated;
            var _token = context.HttpContext.User.Claims.SingleOrDefault(s => s.Type == WebConfig.TOKEN_KEY)?.Value;            
            if (string.IsNullOrWhiteSpace(_token))
            {
                context.Result = new ForbidResult();
                return;
            }           
            _cache.TryGetValue(_token, out string loginStr);
            if (string.IsNullOrWhiteSpace(loginStr))
            {
                context.Result = new ForbidResult();
                return;
            }
            var model = JsonConvert.DeserializeObject<LoginAccountsView>(loginStr);            
            var type = context.HttpContext.Request.Method.ToLower();
            if (model != null && isAuthenticated)
            {
                await Task.CompletedTask;
                return;
            }
            else if (!context.HttpContext.Request.Headers.ContainsKey("SiiaAuth"))
            {
                context.Result = new ForbidResult();
                return;
            }
            else
            {
                var data = new { errcode = 401, success = false, message = "您当前暂未登录，是否立即登录" };
                var result = JsonConvert.SerializeObject(data);
                context.HttpContext.Response.ContentType = "application/json;charset=utf-8";
                await context.HttpContext.Response.WriteAsync(result);
                return;
            }
        }
    }
}
