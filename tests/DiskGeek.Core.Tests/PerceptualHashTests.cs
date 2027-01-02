using Xunit;
using DiskGeek.Core.ImageSimilarity;
using SkiaSharp;

namespace DiskGeek.Core.Tests;

public class PerceptualHashTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("dg-hash-").FullName;

    public void Dispose() => Directory.Delete(_folder, true);

    /// <summary>A picture of a few soft blobs, the same scene at any size.</summary>
    private static SKBitmap Scene(int width, int height, int seed)
    {
        var picture = new SKBitmap(width, height);
        using var canvas = new SKCanvas(picture);
        canvas.Clear(SKColors.Gray);
        var random = new Random(seed);
        for (var i = 0; i < 12; i++)
        {
            using var paint = new SKPaint { Color = new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256)) };
            canvas.DrawCircle((float)random.NextDouble() * width, (float)random.NextDouble() * height, width / 6f, paint);
        }
        return picture;
    }

    private string Save(SKBitmap picture, string name, SKEncodedImageFormat format, int quality = 90)
    {
        var path = Path.Combine(_folder, name);
        using var data = picture.Encode(format, quality);
        File.WriteAllBytes(path, data.ToArray());
        return path;
    }

    [Theory]
    [InlineData("small.jpg", SKEncodedImageFormat.Jpeg, 300, 30)]
    [InlineData("half.png", SKEncodedImageFormat.Png, 600, 90)]
    [InlineData("half.webp", SKEncodedImageFormat.Webp, 600, 60)]
    public void The_same_picture_resized_or_recompressed_looks_the_same(string name, SKEncodedImageFormat format, int width, int quality)
    {
        using var big = Scene(1200, 900, 1);
        using var copy = Scene(width, width * 3 / 4, 1);
        var a = PerceptualHash.Compute(Save(big, "big.png", SKEncodedImageFormat.Png));
        var b = PerceptualHash.Compute(Save(copy, name, format, quality));
        Assert.NotNull(a);
        Assert.NotNull(b);
        Assert.InRange(PerceptualHash.HammingDistance(a.Value, b.Value), 0, 5);
    }

    [Fact]
    public void Different_pictures_look_different()
    {
        using var one = Scene(800, 600, 1);
        using var two = Scene(800, 600, 2);
        var a = PerceptualHash.Compute(Save(one, "one.png", SKEncodedImageFormat.Png))!.Value;
        var b = PerceptualHash.Compute(Save(two, "two.png", SKEncodedImageFormat.Png))!.Value;
        Assert.True(PerceptualHash.HammingDistance(a, b) > 12);
    }

    [Fact]
    public void A_tiff_matches_the_same_picture_as_a_png()
    {
        if (!OperatingSystem.IsWindows()) return;
        using var scene = Scene(800, 600, 1);
        var png = Save(scene, "scene.png", SKEncodedImageFormat.Png);
        var tiff = Path.Combine(_folder, "scene.tiff");
        using (var image = new System.Drawing.Bitmap(png)) image.Save(tiff, System.Drawing.Imaging.ImageFormat.Tiff);
        Assert.InRange(PerceptualHash.HammingDistance(PerceptualHash.Compute(png)!.Value, PerceptualHash.Compute(tiff)!.Value), 0, 2);
    }

    [Fact]
    public void A_file_that_is_not_a_picture_is_skipped()
    {
        var path = Path.Combine(_folder, "broken.jpg");
        File.WriteAllText(path, "not a picture");
        Assert.Null(PerceptualHash.Compute(path));
    }
}
