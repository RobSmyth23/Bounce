using UnityEngine;

public class BallBounce : MonoBehaviour, ICollidable
{
    public void ResolveCollision(ICollidable other)
    {
        // Generic resolver: handle plane or another ball
        Sphere mySphere = GetComponent<Sphere>();

        if (other is SurfacePhysics plane)
        {
            ResolvePlaneCollision(mySphere, plane);
            return;
        }

        BallBounce otherBall = other as BallBounce;
        if (otherBall != null)
        {
            Sphere otherSphere = otherBall.GetComponent<Sphere>();
            ResolveSphereCollision(mySphere, otherSphere);
            return;
        }

        // If other is a raw Sphere component, handle that too
        Sphere otherSph = other as Sphere;
        if (otherSph != null)
        {
            ResolveSphereCollision(mySphere, otherSph);
            return;
        }
    }

    public bool isColliding(ICollidable other)
    {
        BallBounce otherBall = other as BallBounce;
        if (otherBall == null)
            return false;

        Sphere s1 = GetComponent<Sphere>();
        Sphere s2 = otherBall.GetComponent<Sphere>();

        float distance = Vector3.Distance(s1.transform.position, s2.transform.position);

        return distance < (s1.radius + s2.radius);
    }
    // TODO: Calculate plane Time of Impact using the previous and
    // current distances, then find the bounce at impact.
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

    // TODO: Calculate sphere to sphere Time of Impact using the change
    // in surface distance, then solve the
    // velocities at the impact time.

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