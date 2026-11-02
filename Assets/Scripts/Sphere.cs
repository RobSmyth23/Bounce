using UnityEngine;

public class Sphere : MonoBehaviour, ICollidable
{
    public float mass = 1f;
    public float radius = 0.5f;
    public bool isStatic = false;
    public Vector3 velocity;

    public Vector3 acceleration =
        new Vector3(0f, -9.81f, 0f);

    public float CoR = 0.8f;
    internal Vector3 oldVelocity;
    internal Vector3 oldPosition;
   

    public bool isColliding(ICollidable other)
    {
    if (other is SurfacePhysics) 
            return (other as SurfacePhysics).isColliding(this);  
    Sphere otherSphere = other as Sphere;
        return(Vector3.Distance(transform.position, otherSphere.transform.position) < radius + otherSphere.radius);
    }

    void Update()
    {
        if (isStatic)
            return;

        oldVelocity = velocity;
        velocity += acceleration * Time.deltaTime;
        oldPosition = transform.position;
        transform.position += velocity * Time.deltaTime;

        
    }
    public void ResolvePlaneCollision(
        Sphere sphere,
        SurfacePhysics plane)
    {
        Vector3 normal = plane.Normal;

        Vector3 sphereToPlane =
            sphere.transform.position -
            plane.transform.position;

        float distance =
            Vector3.Dot(sphereToPlane, normal)
            - sphere.radius;

        if (distance < 0f)
        {
            Vector3 vParallel =
                Vector3.Project(
                    sphere.velocity,
                    normal);

            Vector3 vPerpendicular =
                sphere.velocity -
                vParallel;

            sphere.velocity =
                vPerpendicular -
                sphere.CoR * vParallel;

            sphere.transform.position -=
                normal * distance;
        }
    }
    public void ResolveCollision(ICollidable other)
    {
        if (other is Sphere)
        {
            ResolveSphereCollision(this, other as Sphere);
        }
        else
        {
            ResolvePlaneCollision(this, other as SurfacePhysics);
        }
    }
    public void ResolveSphereCollision(
        Sphere sphere1,
        Sphere sphere2)
    {
        Vector3 n =
            (sphere2.transform.position -
             sphere1.transform.position)
            .normalized;

        float approachingSpeed =
            Vector3.Dot(
                sphere2.velocity -
                sphere1.velocity,
                n);

        if (approachingSpeed > 0)
            return;

        Vector3 v1Parallel =
            Vector3.Project(
                sphere1.velocity,
                n);

        Vector3 v1Perpendicular =
            sphere1.velocity -
            v1Parallel;

        Vector3 v2Parallel =
            Vector3.Project(
                sphere2.velocity,
                n);

        Vector3 v2Perpendicular =
            sphere2.velocity -
            v2Parallel;

        Vector3 v1ParallelOut =
        (
            (sphere1.mass - sphere2.mass)
            * v1Parallel
            +
            2f * sphere2.mass
            * v2Parallel
        )
        /
        (sphere1.mass + sphere2.mass);

        Vector3 v2ParallelOut =
        (
            (sphere2.mass - sphere1.mass)
            * v2Parallel
            +
            2f * sphere1.mass
            * v1Parallel
        )
        /
        (sphere1.mass + sphere2.mass);

        sphere1.velocity =
            sphere1.CoR *
            v1ParallelOut +
            v1Perpendicular;

        sphere2.velocity =
            sphere2.CoR *
            v2ParallelOut +
            v2Perpendicular;

        float overlap =
            (sphere1.radius + sphere2.radius) -
            Vector3.Distance(
                sphere1.transform.position,
                sphere2.transform.position);

        sphere1.transform.position -=
            n * overlap * 0.5f;

        sphere2.transform.position +=
            n * overlap * 0.5f;
    }
}