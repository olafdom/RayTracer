using System.Globalization;
using RayTracer.Lib.Core;
using RayTracer.Lib.Materials;
using RayTracer.Lib.Objects;

namespace RayTracer.Lib.Loaders;

public class ObjLoader
{
    public Mesh Load(string path, Vec3 position, Material material, float scale = 1.0f)
    {
        List<Vec3> vertices = new();
        List<IHittable> hittables = new();
        Dictionary<string, Material> materials = new();
        Material currentMaterial = new Lambertian(new Vec3(0f, 0f, 0f));

        foreach (var line in File.ReadAllLines(path))
        {
            int commentIndex = line.IndexOf('#');
            string cleanLine = commentIndex >= 0 ? line[..commentIndex] : line;
            var splitLine = cleanLine.Trim().Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries);

            if (splitLine.Length < 2 || splitLine[0] == "#")
                continue;
            
            string op =  splitLine[0];

            switch (op)
            {
                case "v":
                    float v0 = float.Parse(splitLine[1], CultureInfo.InvariantCulture) * scale;
                    float v1 = float.Parse(splitLine[2], CultureInfo.InvariantCulture) * scale;
                    float v2 = float.Parse(splitLine[3], CultureInfo.InvariantCulture) * scale;
                    vertices.Add(new Vec3(v0, v1, v2) + position);
                    break;
                case "vn":
                    break;
                case "vt":
                    break;
                case "f":
                    int a = int.Parse(splitLine[1].Split('/')[0], CultureInfo.InvariantCulture);
                    Vec3 vA = vertices[a - 1];
                    
                    /* triangle or quad:
                     P1 --------- P2
                     |  \    T1   |
                     |     \      |
                     |  T2    \   |
                     P4 --------- P3
                    */
                    for (int i = 2; i < splitLine.Length - 1; i++)
                    {
                        int b = int.Parse(splitLine[i].Split('/')[0], CultureInfo.InvariantCulture);
                        int c = int.Parse(splitLine[i + 1].Split('/')[0], CultureInfo.InvariantCulture);
                        Vec3 vB = vertices[b - 1];
                        Vec3 vC = vertices[c - 1];
                        Vec3 n = Vec3.CrossProduct(vB - vA, vC - vA);
                        if (n.LengthSquared <= 1e-12f)
                            continue;
                        hittables.Add(new Triangle(vA, vB, vC, currentMaterial));
                    }
                    break;
                case "#":
                    break;
                case "mtllib":
                    string directory = Path.GetDirectoryName(path) ?? "";
                    string mtlPath = Path.Combine(directory, splitLine[1]);
                    
                    var mtlLoader = new MtlLoader();
                    materials = mtlLoader.Load(mtlPath);
                    break;
                case "usemtl":
                    currentMaterial = materials.GetValueOrDefault(splitLine[1], material);
                    break;
            }
        }
        
        return new Mesh(hittables);
    }
}