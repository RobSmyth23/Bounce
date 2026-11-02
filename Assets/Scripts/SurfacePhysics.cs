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
     
        if(other is Sphere sphere)
        {
            Vector3 normal = Normal;
            Vector3 sphereToPlane = sphere.transform.position - transform.position;
            float distance = Vector3.Dot(sphereToPlane, normal) - sphere.radius;

            if (distance < 0f)
            {
                Vector3 vParallel = Vector3.Project(sphere.velocity, normal);

                Vector3 vPerpendicular = sphere.velocity - vParallel;

                sphere.velocity = vPerpendicular - sphere.CoR * vParallel;

                sphere.transform.position -= normal * distance;
            }
        }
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
