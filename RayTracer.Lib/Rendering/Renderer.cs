using RayTracer.Lib.Core;
using RayTracer.Lib.Objects;
using System.Threading.Tasks;

namespace RayTracer.Lib.Rendering;

public class Renderer
{
    public int MaxDepth { get; set; } = 50;
    
    public Image Render(Camera camera, IHittable world)
    {
        Image img = new Image(camera.ImageWidth, camera.ImageHeight);

        Parallel.For(0, camera.ImageHeight, y =>
        {
            for (int x = 0; x < camera.ImageWidth; ++x)
            {
                Color colorSum = new Color(0, 0, 0);
                for (int sample = 0; sample < camera.SamplesPerPixel; ++sample)
                {
                    Ray ray = camera.GetRay(x, y);

                    colorSum += RayColor(in ray, MaxDepth, world);
                }

                img[x, y] = (colorSum / camera.SamplesPerPixel);
            }
        });
        return img;
    }
    
    private static Color RayColor(in Ray ray, int depth, IHittable world)
    {
        Ray currentRay = ray;
        Vec3 colorPower = new Vec3(1f, 1f, 1f);
        Color resultColor = new Color(0, 0, 0);

        for (int bounce = 0; bounce < depth; bounce++)
        {
            if (!world.Hit(in currentRay, new (0.001f, float.PositiveInfinity), out HitInfo hitInfo))
                break;

            Color emitted = hitInfo.Material.Emit();
            resultColor = resultColor + (colorPower * emitted);

            if (!hitInfo.Material.Scatter(in currentRay, ref hitInfo, out Vec3 attenuation, out Ray scattered))
                break;

            colorPower = new Vec3(  
                colorPower.X * attenuation.X,
                colorPower.Y * attenuation.Y,
                colorPower.Z * attenuation.Z
            );
            
            /*
             * Russian Roulette Method
             * Ending scattering of some rays, before they reach maxDepth
             * Darker Color => more chance for the ray to stop scattering
             * generating random number from [0,1], if it is greater than brightest R,G,B then break
             */
            if (bounce >= 3)
            {
                float p = MathF.Max(colorPower.X, MathF.Max(colorPower.Y, colorPower.Z));
                if (p <= 0f)
                    break;

                p = Math.Clamp(p, 0.05f, 0.95f);
                if (Random.Shared.NextSingle() > p)
                    break;

                colorPower = colorPower / p;
            }

            currentRay = scattered;
        }

        return resultColor;
    }
}