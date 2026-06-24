using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Siia.Model.Infrastructure;
using Siia.RedisCache;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.MobileWeb
{
    /// <summary>
    /// 身份认证
    /// </summary>
    public class SiiaClientAuthorizeAttribute : AuthorizeAttribute, IAsyncAuthorizationFilter
    {

        private readonly IRedisManager _redisManager;
        public SiiaClientAuthorizeAttribute(IRedisManager _redisManager)
        {
            var c = base.Policy;

            this._redisManager = _redisManager;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var isAuthenticated = context.HttpContext.User.Identity.IsAuthenticated;

            var _token = context.HttpContext.User.Claims.SingleOrDefault(s => s.Type == "clienttoken")?.Value;
            var isInCache = await _redisManager.KeyExistsAsync(_token);

            var type = context.HttpContext.Request.Method.ToLower();

            if (isInCache && isAuthenticated)
            {
                await Task.CompletedTask;
                return;
            }
            context.HttpContext.Response.Redirect("/wechat/clientlogin");
            return;
        }
    }
}
