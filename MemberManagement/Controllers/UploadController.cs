using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MemberManagement.Controllers
{
    public class UploadController : Controller
    {
        private readonly IWebHostEnvironment _environment;

        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> Image(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return Json(new { success = false, message = "请选择文件" });
            }

            var uploadDir = Path.Combine(_environment.WebRootPath, "uploads", "images");
            if (!Directory.Exists(uploadDir))
            {
                Directory.CreateDirectory(uploadDir);
            }

            // Generate a unique filename
            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadDir, fileName);

            try
            {
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return the URL for the uploaded image
                var url = $"/uploads/images/{fileName}";
                return Json(new { success = true, url });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "上传失败：" + ex.Message });
            }
        }

        public class VideoRequest
        {
            public string Url { get; set; }
        }

        [HttpPost]
        public IActionResult ParseVideo([FromBody] VideoRequest request)
        {
            if (request?.Url == null)
            {
                return Json(new { success = false, message = "视频链接不能为空" });
            }

            try
            {
                var url = request.Url.Trim();
                var videoId = "";
                var embedCode = "";

                // Parse Bilibili URL
                if (url.Contains("bilibili.com"))
                {
                    // Extract BV number
                    var bvMatch = System.Text.RegularExpressions.Regex.Match(url, @"BV[a-zA-Z0-9]+");
                    if (bvMatch.Success)
                    {
                        videoId = bvMatch.Value;
                        embedCode = $@"<div style=""position: relative; padding-bottom: 56.25%; height: 0; overflow: hidden;"">
                            <iframe src=""//player.bilibili.com/player.html?bvid={videoId}&page=1"" 
                                    scrolling=""no"" border=""0"" frameborder=""no"" framespacing=""0"" allowfullscreen=""true""
                                    style=""position: absolute; top: 0; left: 0; width: 100%; height: 100%;"">
                            </iframe>
                        </div>";
                    }
                }
                // Parse YouTube URL
                else if (url.Contains("youtube.com") || url.Contains("youtu.be"))
                {
                    if (url.Contains("v="))
                    {
                        videoId = url.Split("v=")[1].Split("&")[0];
                    }
                    else if (url.Contains("youtu.be/"))
                    {
                        videoId = url.Split("youtu.be/")[1];
                    }

                    if (!string.IsNullOrEmpty(videoId))
                    {
                        embedCode = $@"<div style=""position: relative; padding-bottom: 56.25%; height: 0; overflow: hidden;"">
                            <iframe src=""https://www.youtube.com/embed/{videoId}"" 
                                    frameborder=""0"" allow=""accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"" 
                                    allowfullscreen style=""position: absolute; top: 0; left: 0; width: 100%; height: 100%;"">
                            </iframe>
                        </div>";
                    }
                }

                if (string.IsNullOrEmpty(embedCode))
                {
                    return Json(new { success = false, message = "不支持的视频链接格式或无法解析视频ID" });
                }

                return Json(new { success = true, embedCode });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "解析视频链接失败：" + ex.Message });
            }
        }
    }
}