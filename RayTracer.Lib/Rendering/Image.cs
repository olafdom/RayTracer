using System.Text;
using RayTracer.Lib.Core;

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
                
                (byte r, byte g, byte b) = color.ToRgb255();
        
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
}