using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Siia.Common;
using System.Linq;

namespace Siia.WebApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [ServiceFilter(typeof(LogAttribute))]
#if RELEASE
    [Authorize]
#endif
    public class BaseController : ControllerBase
    {
        /// <summary>
        /// 当前用户ID
        /// </summary>
        protected string username
        {
            get
            {
                return this.GetInfo("username");
            }
        }

        /// <summary>
        /// 当前用户ID
        /// </summary>
        protected string account
        {
            get
            {
                if (DebugHelp.IsDebug)
                {
                    return "";
                }

                return this.GetInfo("account");
            }
        }

        /// <summary>
        /// 当前用户ID
        /// </summary>
        protected string customerCode
        {
            get
            {
                return this.GetInfo("customerCode");
            }
        }

        /// <summary>
        /// 当前用户ID
        /// </summary>
        protected string customerId
        {
            get
            {
                return this.GetInfo("customerId");
            }
        }


        /// <summary>
        /// 获取声明信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected string GetInfo(string key)
        {

            var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
            if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == key))
            {
                var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == key).Value;
                return result;
            }
            else
            {
                return string.Empty;
            }
        }
    }
}
