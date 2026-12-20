using ImageServer.Imaging;
using SkiaSharp;

namespace ImageServer.Tests;

public class ImageOrientationTests
{
    [Theory]
    [InlineData(SKEncodedOrigin.TopLeft,     "123", "456")]
    [InlineData(SKEncodedOrigin.TopRight,    "321", "654")]
    [InlineData(SKEncodedOrigin.BottomRight, "654", "321")]
    [InlineData(SKEncodedOrigin.BottomLeft,  "456", "123")]
    [InlineData(SKEncodedOrigin.LeftTop,     "14", "25", "36")]
    [InlineData(SKEncodedOrigin.RightTop,    "41", "52", "63")]
    [InlineData(SKEncodedOrigin.RightBottom, "63", "52", "41")]
    [InlineData(SKEncodedOrigin.LeftBottom,  "36", "25", "14")]
    public void NormalizeOrientation_ArrangesPixelsInDisplayOrder(
        SKEncodedOrigin origin, params string[] expectedRows)
    {
        using var source = CreateBitmap(
            "123",
            "456");

        using var result = source.NormalizeOrientation(origin);

        Assert.Equal(expectedRows, ReadRows(result));
    }

    // Each digit labels one pixel. Store its character code in the red channel as a sample.
    private static SKBitmap CreateBitmap(params string[] rows)
    {
        var bitmap = new SKBitmap(rows[0].Length, rows.Length);
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
                bitmap.SetPixel(x, y, new SKColor((byte)rows[y][x], 0, 0));
        }

        return bitmap;
    }

    private static string[] ReadRows(SKBitmap bitmap)
    {
        var rows = new string[bitmap.Height];
        for (var y = 0; y < bitmap.Height; y++)
        {
            var row = new char[bitmap.Width];
            for (var x = 0; x < bitmap.Width; x++)
                row[x] = (char)bitmap.GetPixel(x, y).Red;

            rows[y] = new string(row);
        }

        return rows;
    }
}
