namespace RayTracer.Lib.Core;

public readonly struct Color
{
    public float R { get; }
    public float G { get; }
    public float B { get; }

    public Color(float r, float g, float b)
    {
        R = r;
        G = g;
        B = b;
    }
    
    public Color(Color color)
    {
        R = color.R;
        G = color.G;
        B = color.B;
    }

    public Color(Vec3 color)
    {
        R = color.X;
        G = color.Y;
        B = color.Z;
    }
    
    public static Color operator -(Color a) => new Color(-a.R, -a.G, -a.B);
    
    public static Color operator +(Color a, Color b) => new Color(a.R + b.R, a.G + b.G, a.B + b.B);
    
    public static Color operator -(Color a, Color b) => new Color(a.R - b.R, a.G - b.G, a.B - b.B);
    
    public static Color operator *(float a, Color v) => new Color(a * v.R, a * v.G, a * v.B);
    
    public static Color operator *(Color v, float a) => new Color(v.R * a, v.G * a, v.B * a);
    
    public static Color operator *(Color a, Color b) => new Color(a.R * b.R, a.G * b.G, a.B * b.B);
    
    public static Color operator /(Color v, float a)
    {
        float inv = 1.0f / a;
        return new Color(v.R * inv, v.G * inv, v.B * inv);
    }
    
    public static Color operator *(Vec3 v, Color c)  => new Color(v.X * c.R, v.Y * c.G, v.Z * c.B);
    
    public static Color operator *(Color c, Vec3 v) => new Color(c.R * v.X, c.G * v.Y, c.B * v.Z);

    //Tone Mapping Reinhard Formula [0 - inf) -> [0, 1)
    private static float SimpleReinhardToneMapping(float c) => c / (c + 1.0f);
    
    //Tone Mapping Aces Filmic Formula
    private static float AcesFilmicToneMapping(float c)
    {
        c = MathF.Max(0, c);
        
        c *= 0.6f;
        float mapped = c * (2.51f * c + 0.03f) / (c * (2.43f * c + 0.59f) + 0.14f);
        return Math.Clamp(mapped, 0.0f, 1.0f);
    }
    

    public (byte r, byte g, byte b) ToRgb24()
    {
        
        float mappedR = AcesFilmicToneMapping(R);
        float mappedG = AcesFilmicToneMapping(G);
        float mappedB = AcesFilmicToneMapping(B);
        
        //Gamma
        float r = MathF.Sqrt(MathF.Max(0, mappedR));
        float g = MathF.Sqrt(MathF.Max(0, mappedG));
        float b = MathF.Sqrt(MathF.Max(0, mappedB));
        
        byte byteR = (byte)(Math.Clamp(r, 0.0f, 0.999f) * 256);
        byte byteG = (byte)(Math.Clamp(g, 0.0f, 0.999f) * 256);
        byte byteB = (byte)(Math.Clamp(b, 0.0f, 0.999f) * 256);

        return (byteR, byteG, byteB);
    }

    public (ushort R, ushort G, ushort B) ToRgb48()
    {
        float mappedR = AcesFilmicToneMapping(R);
        float mappedG = AcesFilmicToneMapping(G);
        float mappedB = AcesFilmicToneMapping(B);
        
        //Gamma
        float r = MathF.Sqrt(MathF.Max(0, mappedR));
        float g = MathF.Sqrt(MathF.Max(0, mappedG));
        float b = MathF.Sqrt(MathF.Max(0, mappedB));
        
        //using Round not to lose perfect white (avoid rounding down always)
        ushort byteR = (ushort)MathF.Round(Math.Clamp(r, 0.0f, 1.0f) * 65535.0f);
        ushort byteG = (ushort)MathF.Round(Math.Clamp(g, 0.0f, 1.0f) * 65535.0f);
        ushort byteB = (ushort)MathF.Round(Math.Clamp(b, 0.0f, 1.0f) * 65535.0f);

        return (byteR, byteG, byteB);
    }
}