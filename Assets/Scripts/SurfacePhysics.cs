using System.IO;
using UnityEngine;

public class SurfacePhysics : MonoBehaviour, ICollidable
{
    public Vector3 Normal
    {
        get
        {
            return transform.up;
        }
    }

    public void ResolveCollision(ICollidable other)
    {
        if (other is Sphere)
        {
            Sphere s = (Sphere)other;
            float d0 = Physics.Parallel(transform.position - s.oldPosition, Normal).magnitude - s.radius;
            float d1 = Physics.Parallel(transform.position - s.transform.position, Normal).magnitude - s.radius;
        }
        //calculations for time of impact
        //https://github.com/Robert-Sheehy/Games-Middleware/blob/main/Time%20Of%20Impact%201.md

    }

    public bool isColliding(ICollidable other)
    {
        if (other is Sphere)
        {
            Sphere otherSphere = other as Sphere;
            Vector3 planeToSphere = otherSphere.transform.position - transform.position;
            Vector3 ParallelComp = Physics.Parallel(planeToSphere, Normal);
            return ParallelComp.magnitude - otherSphere.radius < 0; //d
        }
        return false;
    }
}

// TODO: Use this plane normal and plane position when calculating
// the sphere's signed distance and Time of Impact.

