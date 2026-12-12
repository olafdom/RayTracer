using System.Globalization;
using RayTracer.Lib.Core;
using RayTracer.Lib.Materials;

namespace RayTracer.Lib.Loaders;

public class MtlLoader
{
    public Dictionary<string, Material> Load(string path)
    {
        Dictionary<string, Material> res = new();

        if (!File.Exists(path))
            return res;

        string? currentName = null;
        Vec3 currentColor = new Vec3(0f, 0f, 0f);
        Vec3 emissiveColor = new Vec3(0f, 0f, 0f);
        bool emissive = false;

        void SaveMaterial()
        {
            if (currentName is null)
                return;

            Material material = emissive
                ? new EmissiveMaterial(new Color(emissiveColor), 10.0f)
                : new Lambertian(currentColor);

            res.TryAdd(currentName, material);
        }

        foreach (var line in File.ReadLines(path))
        {
            int commentIndex = line.IndexOf('#');
            string cleanLine = commentIndex >= 0 ? line[..commentIndex] : line;
            var splitLine = cleanLine.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);

            if (splitLine.Length < 2)
                continue;

            string op = splitLine[0];

            switch (op)
            {
                case "newmtl":
                    SaveMaterial();
                    currentName = splitLine[1];
                    currentColor = new Vec3(0f, 0f, 0f);
                    emissiveColor = new Vec3(0f, 0f, 0f);
                    emissive = false;
                    break;

                case "Kd":
                    if (splitLine.Length < 4)
                        break;

                    float r = float.Parse(splitLine[1], CultureInfo.InvariantCulture);
                    float g = float.Parse(splitLine[2], CultureInfo.InvariantCulture);
                    float b = float.Parse(splitLine[3], CultureInfo.InvariantCulture);
                    currentColor = new Vec3(r, g, b);
                    break;

                case "Ke":
                    if (splitLine.Length < 4)
                        break;

                    float er = float.Parse(splitLine[1], CultureInfo.InvariantCulture);
                    float eg = float.Parse(splitLine[2], CultureInfo.InvariantCulture);
                    float eb = float.Parse(splitLine[3], CultureInfo.InvariantCulture);
                    emissiveColor = new Vec3(er, eg, eb);

                    if (er + eg + eb > 1e-6f)
                        emissive = true;
                    break;
            }
        }

        SaveMaterial();

        return res;
    }
}
