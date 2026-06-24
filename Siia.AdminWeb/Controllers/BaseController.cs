using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Newtonsoft.Json;
using Siia.Common;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.RedisCache;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Siia.AutofacIoc;
using Microsoft.Extensions.Caching.Memory;

namespace Siia.AdminWeb.Controllers
{
    /// <summary>
    /// 基础
    /// </summary>
    [ServiceFilter(typeof(SiiaAuthorizeAttribute))]
    [ServiceFilter(typeof(LogAttribute))]
    public class BaseController : Controller
    {
        #region  构造
        private readonly IMemoryCache _cache;

        public BaseController()
        {
            _cache = LiftTimeScopeContainer.Resolve<IMemoryCache>();
        }

        #endregion

        #region 基础属性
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

        /// <summary>
        /// IP地址
        /// </summary>
        public string IP
        {
            get
            {
                return HttpContext.Connection.RemoteIpAddress.ToString();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public string Token
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == WebConfig.TOKEN_KEY))
                {
                    var result = HttpContext.User.Claims.SingleOrDefault(s => s.Type == WebConfig.TOKEN_KEY).Value;
                    return result;
                }
                else
                {
                    return null;
                }

            }
        }

        /// <summary>
        /// 获取当前登陆人
        /// </summary>
        /// <returns></returns>
        public  LoginAccountsView GetUserInfo()
        {
            return this.CurUserInfo;
        }

        /// <summary>
        /// 当前用户ID
        /// </summary>
        public int UserId
        {
            get
            {
                var isAuthenticated = HttpContext.User.Identity.IsAuthenticated;
                if (isAuthenticated && HttpContext.User.Claims.Any(s => s.Type == ClaimTypes.Sid))
                {
                    var result = Convert.ToInt32(HttpContext.User.Claims.SingleOrDefault(s => s.Type == ClaimTypes.Sid).Value);
                    return result;
                }
                else
                {
                    return 0;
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
                    return null;
                }
            }
        }

        /// <summary>
        /// 当前登陆人用户信息
        /// </summary>
        public LoginAccountsView CurUserInfo
        {
            get
            {
                _cache.TryGetValue(this.Token, out string loginStr);
                if (loginStr == null) return null;                
                return JsonConvert.DeserializeObject<LoginAccountsView>(loginStr);
            }
        }

        #endregion

        #region 基础方法

        /// <summary>
        /// 获取泛型信息做下拉选项
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="EnumType"></param>
        /// <param name="AddSelect">是否添加请选择项</param>
        /// <returns></returns>
        public IEnumerable<IntOptionView> GetEnumOPtions<T>(bool? AddSelect = true) where T : Enum
        {
            return GetEnumOPtionsHelp.GetEnumOPtions<T>(AddSelect);
        }






        #endregion

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            ViewBag.NodeName = Request.Query["nodename"];
            base.OnActionExecuting(filterContext);
        }

    }

   

}