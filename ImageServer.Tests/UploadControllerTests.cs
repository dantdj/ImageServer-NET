using ImageServer.Controllers;
using Microsoft.AspNetCore.Http;

namespace ImageServer.Tests;

public class UploadControllerTests
{
    [Fact]
    public void Upload_ExifRotatedJpeg_ReturnsDisplayedDimensions()
    {
        var controller = new UploadController();
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Samples", "exif-rotated.jpg"));
        var file = new FormFile(stream, 0, stream.Length, "file", "exif-rotated.jpg");
        var expectedWidth = 1280;
        var expectedHeight = 720;

        var result = controller.Upload(file).Value;

        Assert.NotNull(result);
        Assert.Equal(expectedWidth, result.Width);
        Assert.Equal(expectedHeight, result.Height);
    }
}
