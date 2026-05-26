using Microsoft.AspNetCore.Mvc;

namespace WMS.Api.Controllers.Common;

/// <summary>
/// 文件上传控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Tags("通用 - 文件上传")]
public class UploadController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public UploadController(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>
    /// 上传图片
    /// </summary>
    [HttpPost("image")]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return Ok(new { code = 400, message = "请选择要上传的图片" });

        var ext = Path.GetExtension(file.FileName).ToLower();
        if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
            return Ok(new { code = 400, message = "只支持 jpg、png、gif、webp 格式" });

        var dir = Path.Combine(_env.ContentRootPath, "Uploads", "images");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(dir, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var url = $"/uploads/images/{fileName}";
        return Ok(new { code = 200, message = "上传成功", data = url });
    }
}