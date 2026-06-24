using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Siia.Model.Enum;
using Siia.Model.Infrastructure;
using System;
using System.Drawing.Imaging;
using System.IO;
using System.Threading.Tasks;
namespace Siia.AdminWeb.Controllers
{

    [AllowAnonymous]
    public class MediaController : BaseController
    {
        private readonly IHostEnvironment _hostEnvironment;

        public MediaController(IHostEnvironment hostEnvironment)
        {
            _hostEnvironment = hostEnvironment;
        }

        /// <summary>
        /// 上传素材
        /// </summary>
        /// <param name="type">类型</param>
        /// <returns></returns>
        public IActionResult Upload([FromRoute] string group, [FromRoute] MediaTypeEnum type)
        {
            try
            {
                var files = Request.Form.Files;
                if ((files == null || files.Count <= 0)) throw new Exception("未获取到上传图片/视频/附件");
                var file = files[0];
                if (file.Length <= 0) throw new Exception("上传图片/视频/附件不能为空");
                var folderPath = @"\UploadFiles\" + FromPath(type) + group + $"/{DateTime.Now:yyyy-MM-dd}";
                var hostFolderPath = $"{_hostEnvironment.ContentRootPath}/wwwroot/{folderPath}";
                if (!Directory.Exists(hostFolderPath)) Directory.CreateDirectory(hostFolderPath);
                var fileName = file.FileName;
                var fileExt = Path.GetExtension(fileName);
                var newFileName = $"{Guid.NewGuid():N}{fileExt}";
                var filePath = $"{folderPath}{(folderPath.EndsWith("/") ? "" : "/")}{newFileName}";
                var hostFilePath = $"{hostFolderPath}{(hostFolderPath.EndsWith("/") ? "" : "/")}{newFileName}";
                using (var stream = System.IO.File.Create(hostFilePath))
                {
                    file.CopyTo(stream);
                }
                if (type == MediaTypeEnum.Accessory)
                {
                    filePath = "";
                    using var document = PdfiumViewer.PdfDocument.Load(hostFilePath);
                    for (int pageIndex = 0; pageIndex < document.PageCount; pageIndex++)
                    {
                        var pageImage = document.Render(pageIndex, 600, 600, true);
                        var imageName = Path.GetFileNameWithoutExtension(newFileName);
                        var imageFullName = $"{imageName}_{pageIndex + 1}.png";
                        string imageOutputPath = Path.Combine(hostFolderPath, imageFullName);
                        pageImage.Save(imageOutputPath, ImageFormat.Png);
                        filePath += $"{folderPath}{(folderPath.EndsWith("/") ? "" : "/")}{imageFullName};";
                    }
                    filePath += $"{folderPath}/{newFileName};";
                    filePath = filePath.TrimEnd(';');
                }
                return Json(new RespondInfo() { Status = true, Message = "上传成功", Data = filePath });
            }
            catch (Exception e)
            {
                return Json(new RespondInfo() { Status = false, Message = e.Message });
            }
        }

        private void ConvertPdfToImages(string pdfFilePath, string outputFolder)
        {
            using var document =  PdfiumViewer.PdfDocument.Load(pdfFilePath);
            for (int pageIndex = 0; pageIndex < document.PageCount; pageIndex++)
            {
                var pageImage = document.Render(pageIndex, 300, 300, true);
                var name = Path.GetFileNameWithoutExtension(pdfFilePath);
                string imageOutputPath = Path.Combine(outputFolder, $"{name}_{pageIndex + 1}.png");
                pageImage.Save(imageOutputPath, ImageFormat.Png);
            }
        }

        /// <summary>
        /// 图片类型匹配路径
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        private string FromPath(MediaTypeEnum type) => type switch
        {
            MediaTypeEnum.Accessory => @"\Accessory\",
            MediaTypeEnum.Image => @"\Images\",
            MediaTypeEnum.Video => @"\Videos\",
            _ => throw new ArgumentException(message: "invalid enum value", paramName: nameof(type)),
        };

       
    }
}
