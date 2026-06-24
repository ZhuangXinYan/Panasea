using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Siia.AdminWeb.Controllers;
using Siia.Common;
using Siia.IService;
using Siia.Model.Infrastructure;
using Siia.Model;
using Siia.ModelViews.SearchView;
using Siia.ModelViews.Views;
using Siia.Service;
using Microsoft.Extensions.Options;
using Siia.RedisCache;

namespace Siia.AdminWeb.Areas.SaConfig.Controllers
{
    [Area("SaConfig")]
    public class SaConfigController : BaseController
    {
        #region 构造函数

        private readonly ISAConfigService saConfigService;
        private readonly IHostEnvironment _hostEnvironment;
        private IOptions<RedisConnSetting> _redisOptions;

        public SaConfigController(ISAConfigService _saConfigService, IHostEnvironment hostEnvironment, IOptions<RedisConnSetting> redisOptions)
        {
            this.saConfigService = _saConfigService;
            _hostEnvironment = hostEnvironment;
            _redisOptions = redisOptions;
        }

        #endregion

        #region 参数配置

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> GetViewListData(SAConfigSearch search)
        {
            var data = await this.saConfigService.GetPageListAsync(search);
            return Json(data);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("删除配置")]
        public async Task<JsonResult> DeleteByIdList(IEnumerable<int> idList)
        {
            var result = new RespondInfo();
            result.Status = await this.saConfigService.DeleteByKeyAsync(idList) > 0;
            result.Message = !(result.Status ?? false) ? "操作失败" : "删除成功";
            return Json(result);
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("删除配置")]
        public async Task<JsonResult> DeleteById(int id)
        {
            var result = new RespondInfo();
            result.Status = await this.saConfigService.DeleteByKeyAsync(id) > 0;
            result.Message = !(result.Status ?? false) ? "操作失败" : "删除成功";
            return Json(result);
        }

        public IActionResult Edit()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetConfigTypeSelectOptions()
        {
            return Json(base.GetEnumOPtions<ConfigTypeEnum>(false));
        }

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

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpPost]
        [LogInfo("编辑配置")]
        public async Task<JsonResult> EditConfig(SAConfigView view)
        {
            if (view.Id>0) view.UpdateUserId = UserId;
            else view.CreateUserId = UserId;
            return Json(await this.saConfigService.Edit(view));
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<JsonResult> GeSAConfig(int id)
        {
            return Json(await this.saConfigService.GeListAsync(id));
        }

        [HttpGet]
        public async Task<JsonResult> GetConfigAsync(string key)
        {
            return Json((await this.saConfigService.GetAllAsync()).Where(p=>p.KeyName == key));
        }

        #endregion
      
    }
}