using ImageServer.Imaging;
using Microsoft.AspNetCore.Mvc;
using SkiaSharp;

namespace ImageServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UploadController : ControllerBase
{
    [HttpPost]
    public ActionResult<UploadResponse> Upload(IFormFile file)
    {
        using var stream = file.OpenReadStream();
        using var codec = SKCodec.Create(stream);
        if (codec is null)
        {
            return BadRequest(new { error = "Invalid or unsupported image." });
        }

        var size = codec.EncodedOrigin.GetDisplaySize(codec.Info.Size);
        return new UploadResponse(size.Width, size.Height);
    }
}
