using System.Text;
using RayTracer.Lib.Core;

using SkiaSharp;

namespace RayTracer.Lib.Rendering;

public class Image
{
    public int Width { get; }
    public int Height { get; }
    private Color[] Pixels { get; }

    public Image(int width, int height)
    {
        Width = width;
        Height = height;
        Pixels = new Color[width * height];
    }

    public Color this[int x, int y]
    {
        get => Pixels[y * Width + x];
        set => Pixels[y * Width + x] = value;
    }

    public void GeneratePpm()
    {
        using StreamWriter sw = new StreamWriter("image.ppm");
        sw.WriteLine("P3");
        sw.WriteLine($"{Width} {Height}");
        sw.WriteLine("255");
        
        for (int y = 0; y < Height; ++y)
        {
            for (int x = 0; x < Width; ++x)
            {
                Color color = this[x, y];
                
                (byte r, byte g, byte b) = color.ToRgb24();
        
                sw.Write(r);
                sw.Write(' ');
                sw.Write(g);
                sw.Write(' ');
                sw.Write(b);
                sw.Write('\t');
            }
            sw.WriteLine();
        }
    }
    
    public void GeneratePng()
    {
        using var bitmap = new SKBitmap(Width, Height, SKColorType.Rgba8888, SKAlphaType.Opaque);
        Span<byte> pixels = bitmap.GetPixelSpan();
        for (int y = 0; y < Height; y++)
        {
            int rowOffset = y * bitmap.RowBytes;
            for (int x = 0; x < Width; x++)
            {
                (byte r, byte g, byte b) = this[x, y].ToRgb24();
                
                
                /*
                 Bitmap:
                 Pixel x=0         Pixel x=1         Pixel x=2...
                [R0][G0][B0][A0] | [R1][G1][B1][A1] | [R2][G2][B2][A2] ...
                */
                int offset = rowOffset + x * 4;
                pixels[offset + 0] = r;
                pixels[offset + 1] = g;
                pixels[offset + 2] = b;
                pixels[offset + 3] = 255; // Alpha
            }
        }
        using FileStream stream = File.Create("image.png");
        bitmap.Encode(stream, SKEncodedImageFormat.Png, quality: 100);
    }
}