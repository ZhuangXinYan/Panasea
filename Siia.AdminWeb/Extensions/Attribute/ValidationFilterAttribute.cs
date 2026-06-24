using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Siia.Model.Infrastructure;
using System.Linq;

namespace Siia.AdminWeb
{
    /// <summary>
    /// 模型验证过滤器
    /// </summary>
    public class ValidationFilterAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            // 模型验证
            if (context.ModelState.IsValid == false)
            {
                var result = context.ModelState.Keys.SelectMany(key => context.ModelState[key].Errors.Select(x => $"【{key}】{x.ErrorMessage}")).ToList();
                context.Result = new ObjectResult(new RespondInfo() { Status = false, Message = $"请求失败，{(string.Join(";", result))}", Data = null });
            }            
        }
    }
}
