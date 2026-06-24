using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Siia.MobileWeb
{
    public class LogAttribute : ActionFilterAttribute
    {

        private readonly IActionDescriptorCollectionProvider actionDescriptorCollection;
        private readonly ILogger<LogAttribute> _logger;


        public LogAttribute(
            IActionDescriptorCollectionProvider actionDescriptorCollection,
            ILogger<LogAttribute> _logger
            )
        {
            this.actionDescriptorCollection = actionDescriptorCollection;
            this._logger = _logger;
        }


        /// <summary>
        /// 执行异步Action 过滤器
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        /// <returns></returns>
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var _req = context.HttpContext.Request;
            var url = _req.Scheme + "://" + _req.Host + _req.PathBase + _req.Path + _req.QueryString;

            var _logText = url;

            var controllerActionDescriptor = context.ActionDescriptor as ControllerActionDescriptor;
            if (controllerActionDescriptor != null)
            {
                var actionAttributes = (LogInfoAttribute)controllerActionDescriptor.MethodInfo.GetCustomAttribute(typeof(LogInfoAttribute));

                if (string.IsNullOrEmpty(actionAttributes?.LogText))
                {
                    await next.Invoke();
                    return;
                }

                _logText = (actionAttributes?.LogText) ?? url;
            }

            var _request = new
            {
                context.ActionArguments,
                RequestTime = DateTime.Now
            };

            var _respond = await next.Invoke();

            _logger.LogInformation(JsonConvert.SerializeObject(new
            {
                Claims = context.HttpContext?.User?.Claims?.ToDictionary(k => k.Type, v => v.Value),
                LogText = _logText,
                Url = url,
                RemoteIpAddress = context.HttpContext.Connection.RemoteIpAddress.ToString(),
                HttpMethod = context.HttpContext.Request.Method,
                Request = _request,
                Response = new
                {
                    content = _respond.Result,
                    ResponseTime = DateTime.Now
                }
            }));
        }
    }
}
