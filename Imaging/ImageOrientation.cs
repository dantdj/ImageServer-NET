using SkiaSharp;

namespace ImageServer.Imaging;

public static class ImageOrientation
{
    public static SKSizeI GetDisplaySize(this SKEncodedOrigin origin, SKSizeI encodedSize) =>
        origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop
            or SKEncodedOrigin.LeftBottom or SKEncodedOrigin.RightBottom
            ? new SKSizeI(encodedSize.Height, encodedSize.Width)
            : encodedSize;

    /// <summary>
    /// Rotates or reflects the pixels to match the image's intended display orientation.
    /// </summary>
    /// <param name="source">The decoded bitmap in its original pixel orientation.</param>
    /// <param name="origin">The orientation reported by <see cref="SKCodec.EncodedOrigin"/> for the source image.</param>
    /// <returns>A new bitmap reflecting the image as metadata intended it to be oriented.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="origin"/> is not a recognised <see cref="SKEncodedOrigin"/> value.
    /// </exception>
    public static SKBitmap NormalizeOrientation(this SKBitmap source, SKEncodedOrigin origin)
    {
        var size = origin.GetDisplaySize(source.Info.Size);
        var width = size.Width;
        var height = size.Height;

        // Map encoded pixel edges into the positive coordinates of the output canvas.
        var transform = origin switch
        {
            SKEncodedOrigin.TopLeft => SKMatrix.Identity,
            SKEncodedOrigin.TopRight => SKMatrix.CreateScale(-1, 1, width / 2f, 0),
            SKEncodedOrigin.BottomRight => SKMatrix.CreateScale(-1, -1, width / 2f, height / 2f),
            SKEncodedOrigin.BottomLeft => SKMatrix.CreateScale(1, -1, 0, height / 2f),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, width, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, width, -1, 0, height, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, height, 0, 0, 1),
            _ => throw new ArgumentOutOfRangeException(nameof(origin))
        };

        var output = new SKBitmap(source.Info.WithSize(size));
        using var canvas = new SKCanvas(output);
        canvas.SetMatrix(transform);
        canvas.DrawBitmap(source, 0, 0, new SKSamplingOptions());
        return output;
    }
}
