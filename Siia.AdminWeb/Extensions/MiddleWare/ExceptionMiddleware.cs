using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Siia.IService;
using Siia.RedisCache;
using Siia.ThirdPartyService.Email;
using System;
using System.Threading.Tasks;

namespace Siia.AdminWeb
{
    /// <summary>
    /// 全局异常处理中间件
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IEmailService emailService;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> _logger, IEmailService emailService)
        {
            _next = next;
            this._logger = _logger;
            this.emailService = emailService;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// 操作异常处理
        /// </summary>
        /// <param name="context"></param>
        /// <param name="statusCode"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            try
            {
                var _req = context.Request;
                var url = _req.Scheme + "://" + _req.Host + _req.PathBase + _req.Path + _req.QueryString;

                _logger.LogWarning(ex, ex.Message + "。" + "路径：" + url);
                await this.emailService.SendEmailAsync("系统异常", ex);
            }
            catch (Exception)
            {
            }

            var requestType = context.Request.Method.ToLower();

            if (requestType == "get" && !context.Request.Headers.ContainsKey("SiiaAuth"))
            {
                context.Response.Redirect("/Account/Error?msg=" + ex.Message);
            }
            else
            {
                var data = new { errcode = 500, success = false, Message = ex.Message };
                var result = JsonConvert.SerializeObject(data);
                context.Response.ContentType = "application/json;charset=utf-8";
                await context.Response.WriteAsync(result);
            }
        }
    }
}
