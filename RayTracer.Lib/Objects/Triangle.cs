using RayTracer.Lib.Core;
using RayTracer.Lib.Materials;

namespace RayTracer.Lib.Objects;

public sealed class Triangle : IHittable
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

    /// <summary>
    /// Takes 3 vertices of a triangle and material
    /// </summary>
    public Triangle(Vec3 v0, Vec3 v1, Vec3 v2, Material material)
    {
        Q = v0;
        U = v1 - v0;
        V = v2 - v0;
        Material = material;

        Vec3 n = Vec3.CrossProduct(U, V);
        Normal = n.Normalize();
        D = Vec3.DotProduct(Q, Normal);
        W = n / Vec3.DotProduct(n, n);

        var firstEdgeAabb = new Aabb(Q, Q + U);
        var secondEdgeAabb = new Aabb(Q, Q + V);
        Aabb = new Aabb(firstEdgeAabb, secondEdgeAabb);
    }
    
    public static Triangle FromEdges(Vec3 q, Vec3 u, Vec3 v, Material material)
        => new Triangle(q, q + u, q + v, material);
    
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

        if (alpha < 0f || beta < 0f || alpha + beta > 1f)
            return false;
        
        hitInfo.T = t;
        hitInfo.Position = intersection;
        hitInfo.SetFaceNormal(ray, Normal);
        hitInfo.Material = Material;
        return true;
    }
}