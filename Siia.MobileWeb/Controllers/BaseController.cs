using Microsoft.AspNetCore.Mvc;
using Siia.Model.Infrastructure;
using System.Linq;
using System.Security.Claims;

namespace Siia.MobileWeb.Controllers
{
    [ServiceFilter(typeof(LogAttribute))]
    public class BaseController : Controller
    {

        /// <summary>
        /// 完整URL
        /// </summary>
        public string AbsoluteUri
        {
            get
            {
                var _req = HttpContext.Request;
                return _req.Scheme + "://" + _req.Host + _req.PathBase + _req.Path + _req.QueryString;
            }
        }

        public string IP
        {
            get
            {
                return HttpContext.Connection.RemoteIpAddress.ToString();
            }
        }
    }


    [ServiceFilter(typeof(SiiaAuthorizeAttribute))]
    public class AuthBaseController : BaseController
    {
        /// <summary>
        /// 当前用户ID
        /// </summary>
        public string UserId
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == ClaimTypes.Sid))
                {
                    var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == ClaimTypes.Sid).Value;
                    return result;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// 当前用户名称
        /// </summary>
        public string UserName
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == ClaimTypes.Name))
                {
                    var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == ClaimTypes.Name).Value;
                    return result;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// 当前用户在redis中的key
        /// </summary>
        public string RedisToken
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == WebConfig.MOBILE_TOKEN_KEY))
                {
                    var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == WebConfig.MOBILE_TOKEN_KEY).Value;
                    return result;
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        /// <summary>
        /// 当前用户的Phone
        /// </summary>
        public string Phone
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == "phone"))
                {
                    var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == "phone").Value;
                    return result;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
}
