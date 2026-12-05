using RayTracer.Lib.Core;
using RayTracer.Lib.Materials;

namespace RayTracer.Lib.Objects;

public sealed class Quad : IHittable
{
    public Vec3 Q;
    public Vec3 U;
    public Vec3 V;
    public Material Material;
    public Aabb Aabb { get; }

    public Quad(Vec3 q, Vec3 u, Vec3 v, Material material)
    {
        Q = q;
        U = u;
        V = v;
        Material = material;

        var firstDiagonalAabb = new Aabb(Q, Q + U + V);
        var secondDiagonalAabb = new Aabb(Q + u, Q + v);
        Aabb = new Aabb(firstDiagonalAabb, secondDiagonalAabb);
    }
    
    public bool Hit(in Ray ray, Interval tInterval, out HitInfo hitInfo)
    {
        throw new NotImplementedException();
    }
}