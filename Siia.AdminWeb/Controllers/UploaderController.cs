using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Siia.Model.Infrastructure;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Siia.AdminWeb.Controllers
{

    [AllowAnonymous]
    public class UploaderController : BaseController
    {
        private readonly IHostEnvironment hostEnvironment;
        private readonly IConfiguration Configuration;

        public UploaderController(
            IHostEnvironment hostEnvironment,
            IConfiguration Configuration
            )
        {
            this.hostEnvironment = hostEnvironment;
            this.Configuration = Configuration;
        }

        /// <summary>
        /// 上传文件
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<JsonResult> UploadFile()
        {
            #region 验证

            var files = Request.Form.Files;
            if (files == null || files.Count <= 0)
            {
                return Json(new RespondInfo()
                {
                    Status = false,
                    Message = "请选择要上传的文件！"
                });
            }
            var file = files[0];


            #endregion

            //文件夹
            var folder = Request.Query["fd"] + "/";


            string folderPath = folder + DateTime.Now.ToString("yyyyMMdd") + "/";//文件路径

            var _rootpath = hostEnvironment.ContentRootPath + "/wwwroot/";

            if (!string.IsNullOrWhiteSpace(this.Configuration["NetFileSet:NetFileRoot"]))
            {
                _rootpath = this.Configuration["NetFileSet:NetFileRoot"];
            }

            string hostFolderPath = $"{_rootpath}{folderPath}";//绝对路径

            if (!Directory.Exists(hostFolderPath))
            {
                Directory.CreateDirectory(hostFolderPath);
            }

            string fileName = file.FileName;

            string fileExt = fileName.Substring(fileName.LastIndexOf('.') + 1);
            string newFileName = $"{System.Guid.NewGuid().ToString("N")}.{fileExt}";
            string filePath = $"{folderPath}{(folderPath.EndsWith("/") ? "" : " / ")}{newFileName}";


            if (!string.IsNullOrWhiteSpace(this.Configuration["NetFileSet:VirtualRoot"]))
            {

                filePath = this.Configuration["NetFileSet:VirtualRoot"] + "/" + filePath;
            }

            string hostFilePath = $"{hostFolderPath}/{(hostFolderPath.EndsWith("/") ? "" : " / ")}{newFileName}";

            using (var stream = System.IO.File.Create(hostFilePath))
            {
                await file.CopyToAsync(stream);
            }

            var result = new RespondInfo() { Data = new { url = filePath, name = fileName } };
            result.Message = "上传成功";
            result.Status = true;

            return Json(result);
        }

        /// <summary>
        ///下载文件
        /// </summary>
        /// <param name="path"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpGet]
        public IActionResult GetFile(string path, string name)
        {
            var _rootpath = hostEnvironment.ContentRootPath + "/wwwroot/";

            if (!string.IsNullOrWhiteSpace(this.Configuration["NetFileSet:NetFileRoot"]))
            {
                _rootpath = this.Configuration["NetFileSet:NetFileRoot"];
                path = path.Substring((this.Configuration["NetFileSet:VirtualRoot"] ?? string.Empty).Length);
            }

            var fs = new FileStream(_rootpath + path.TrimStart('/'), FileMode.OpenOrCreate);
            return File(fs, "application/octet-stream", name);
        }

    }
}
