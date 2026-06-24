using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Siia.WebApi.Controllers
{
    /// <summary>
    /// 首页
    /// </summary>
    public class HomeController : BaseController
    {
        #region IOC


        public HomeController(
            )
        {
        }

        #endregion

        /// <summary>
        /// 查询
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [LogInfo("测试")]
        public IActionResult GetInfo()
        {
            return Content("hello World");
        }

    }
}
