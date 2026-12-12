using RayTracer.Lib.Core;
using RayTracer.Lib.Materials;

namespace RayTracer.Lib.Objects;

public sealed class Quad : IHittable
{
    private const float Epsilon = 1e-6f;
    public Vec3 Q;
    public Vec3 U;
    public Vec3 V;
    public Vec3 Normal;
    public Vec3 W;
    public float D;
    public Material Material;
    public Aabb Aabb { get; }

    public Quad(Vec3 q, Vec3 u, Vec3 v, Material material)
    {
        Q = q;
        U = u;
        V = v;
        Material = material;
        
        Vec3 n = Vec3.CrossProduct(U, V);
        Normal = n.Normalize();
        D = Vec3.DotProduct(Q, Normal);
        W = n / Vec3.DotProduct(n, n);

        var firstDiagonalAabb = new Aabb(Q, Q + U + V);
        var secondDiagonalAabb = new Aabb(Q + u, Q + v);
        Aabb = new Aabb(firstDiagonalAabb, secondDiagonalAabb);
    }
    
    public bool Hit(in Ray ray, Interval tInterval, out HitInfo hitInfo)
    {
        hitInfo = default;
        
        float denominator = Vec3.DotProduct(Normal, ray.Direction);
        
        if (MathF.Abs(denominator) < Epsilon)
            return false;

        float t = (D - Vec3.DotProduct(Normal, ray.Origin)) / denominator;
        
        if (t < tInterval.Min || t > tInterval.Max) 
            return false;
        
        Vec3 intersection = ray.At(t);
        Vec3 planarIntersectionVec = intersection - Q;
        float alpha = Vec3.DotProduct(W, Vec3.CrossProduct(planarIntersectionVec, V));
        float beta = Vec3.DotProduct(W, Vec3.CrossProduct(U, planarIntersectionVec));

        if (alpha is < 0f or > 1f || beta is < 0f or > 1f)
            return false;
        
        hitInfo.T = t;
        hitInfo.Position = intersection;
        hitInfo.SetFaceNormal(ray, Normal);
        hitInfo.Material = Material;
        return true;
    }
}