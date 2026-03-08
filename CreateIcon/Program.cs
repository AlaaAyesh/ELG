using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

var baseDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
var pngPath = Path.Combine(baseDir, "image", "logo.png");
var icoPath = Path.Combine(baseDir, "image", "elg.ico");

pngPath = Path.GetFullPath(pngPath);
icoPath = Path.GetFullPath(icoPath);

if (!File.Exists(pngPath))
{
    Console.WriteLine("logo.png not found: " + pngPath);
    return 1;
}

using var src = Image.FromFile(pngPath) as Bitmap;
if (src == null) { Console.WriteLine("Invalid image"); return 1; }

var sizes = new[] { 256, 48, 32, 16 };
var images = new List<(int Size, byte[] Data)>();

foreach (var s in sizes)
{
    using var bmp = new Bitmap(s, s);
    using var g = Graphics.FromImage(bmp);
    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
    g.DrawImage(src, 0, 0, s, s);
    images.Add((s, BitmapToIconBytes(bmp)));
}

WriteIcoFile(icoPath, images.Select(x => (x.Size, x.Data)).ToList());
Console.WriteLine("Created: " + icoPath);
return 0;

static byte[] BitmapToIconBytes(Bitmap bmp)
{
    using var ms = new MemoryStream();
    bmp.Save(ms, ImageFormat.Png);
    return ms.ToArray();
}

static void WriteIcoFile(string path, List<(int Size, byte[] PngData)> images)
{
    using var fs = File.Create(path);
    using var bw = new BinaryWriter(fs);

    bw.Write((ushort)0);
    bw.Write((ushort)1);
    bw.Write((ushort)images.Count);

    var offset = 6 + 16 * images.Count;
    foreach (var img in images)
    {
        var size = img.Size;
        bw.Write((byte)(size >= 256 ? 0 : size));
        bw.Write((byte)(size >= 256 ? 0 : size));
        bw.Write((byte)0);
        bw.Write((byte)0);
        bw.Write((ushort)1);
        bw.Write((ushort)32);
        bw.Write((uint)img.PngData.Length);
        bw.Write((uint)offset);
        offset += img.PngData.Length;
    }
    foreach (var img in images)
        bw.Write(img.PngData);
}
