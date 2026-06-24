using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Siia.AdminWeb.Controllers;
using Siia.Common;
using Siia.IService;
using Siia.Model.Infrastructure;
using Siia.RedisCache;

namespace Siia.AdminWeb.Areas.Channel.Controllers
{
    [Area("Channel")]
    public class CustomerController : BaseController
    {
        #region 构造函数

        private readonly ICustomerService customerService;
        private readonly IHostEnvironment _hostEnvironment;
        private IOptions<RedisConnSetting> _redisOptions;

        public CustomerController(ICustomerService _customerService, IHostEnvironment hostEnvironment, IOptions<RedisConnSetting> redisOptions)
        {
            this.customerService = _customerService;
            _hostEnvironment = hostEnvironment;
            _redisOptions = redisOptions;
        }

        #endregion

        #region 视图

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Edit()
        {
            return View();
        }

        #endregion

        #region 客户管理

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetViewListData(CustomerSearch search)
        {
            var data = await this.customerService.GetPageListAsync(search);
            return Json(data);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("删除客户")]
        public async Task<JsonResult> DeleteByIdList(IEnumerable<int> idList)
        {
            var result = new RespondInfo();
            result.Status = await this.customerService.DeleteByKeyAsync(idList) > 0;
            result.Message = !(result.Status ?? false) ? "操作失败" : "删除成功";
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("删除客户")]
        public async Task<JsonResult> DeleteById(int id)
        {
            var result = new RespondInfo();
            result.Status = await this.customerService.DeleteByKeyAsync(id) > 0;
            result.Message = !(result.Status ?? false) ? "操作失败" : "删除成功";
            return Json(result);
        }

        /// <summary>
        /// 编辑客户
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("编辑客户")]
        public async Task<JsonResult> EditCustomer(CustomerView view)
        {
            if (view.Id > 0) view.UpdateUserId = UserId;
            else view.CreateUserId = UserId;
            return Json(await this.customerService.Edit(view));
        }

        /// <summary>
        /// 获取客户
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GetCustomer(int id)
        {
            return Json(await this.customerService.GetByIdAsync(id));
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        public IActionResult Upload(string group)
        {
            try
            {
                var files = Request.Form.Files;
                if ((files == null || files.Count <= 0)) throw new Exception("未获取到上传文件");
                var file = files[0];
                if (file.Length <= 0) throw new Exception("上传文件不能为空");
                var fileName = file.FileName;

                var folderPath = @"\UploadFiles\" + group + $"/{DateTime.Now:yyyy-MM-dd}";
                var hostFolderPath = $"{_hostEnvironment.ContentRootPath}/wwwroot/{folderPath}";
                if (!Directory.Exists(hostFolderPath)) Directory.CreateDirectory(hostFolderPath);
                var fileExt = Path.GetExtension(fileName);
                var newFileName = $"{Guid.NewGuid():N}{fileExt}";
                var filePath = $"{folderPath}{(folderPath.EndsWith("/") ? "" : "/")}{newFileName}";
                var hostFilePath = $"{hostFolderPath}{(hostFolderPath.EndsWith("/") ? "" : "/")}{newFileName}";
                using (var stream = System.IO.File.Create(hostFilePath))
                {
                    file.CopyTo(stream);
                }
                return Json(new RespondInfo() { Status = true, Message = "上传成功", Data = filePath });
            }
            catch (Exception e)
            {
                return Json(new RespondInfo() { Status = false, Message = e.Message });
            }
        }

        #endregion
    }
}
