using System.Runtime.InteropServices;
using RayTracer.Lib.Core;

namespace RayTracer.Lib.Objects;

public sealed class Mesh : IHittable
{
    private List<IHittable> Objects { get; }
    public Aabb Aabb => _bvhTree.Aabb;
    private readonly BvhTree _bvhTree;

    public Mesh(List<IHittable> hittables)
    {
        Objects = hittables;
        _bvhTree = new BvhTree(CollectionsMarshal.AsSpan(Objects));
    }
    
    public bool Hit(in Ray ray, Interval tInterval, out HitInfo hitInfo)
    {
        if (Objects.Count == 0)
        {
            hitInfo = default;
            return false;
        }
        
        return _bvhTree.Hit(ray, tInterval, out hitInfo);    
    }
}