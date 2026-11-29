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
        if (other is not Sphere sphere)
            return;

        Vector3 normal = Normal.normalized;

        float frameTime = Time.deltaTime;

        if (frameTime <= 0f)
            return;

        // Distance at the beginning of the frame.
        Vector3 oldSphereToPlane =
            sphere.oldPosition - transform.position;

        float d0 =
            Vector3.Dot(oldSphereToPlane, normal)
            - sphere.radius;

        // Distance at the end of the frame.
        Vector3 currentSphereToPlane =
            sphere.transform.position - transform.position;

        float d1 =
            Vector3.Dot(currentSphereToPlane, normal)
            - sphere.radius;

        // Handle a sphere that is already touching or penetrating
        // the plane.
        if (d0 <= 0f)
        {
            // Correct any penetration.
            if (d1 < 0f)
            {
                sphere.transform.position -= normal * d1;
            }

            // Only bounce if the sphere is moving into the plane.
            float normalSpeed = Vector3.Dot(sphere.velocity, normal);

            if (normalSpeed < 0f)
            {
                Vector3 contactvParallel =
                    Vector3.Project(sphere.velocity, normal);

                Vector3 contactvPerpendicular =
                    Vector3.ProjectOnPlane(sphere.velocity, normal);

                sphere.velocity =
                    contactvPerpendicular - sphere.CoR * contactvParallel;
            }

            return;
        }

        // No collision this frame.
        if (d1 >= 0f)
            return;

        float dropSpeed = (d1 - d0) / frameTime;

        if (dropSpeed >= 0f)
            return;

        // Calculate Time of Impact.
        float impactTime = -d0 / dropSpeed;

        if (impactTime < 0f || impactTime > frameTime)
            return;

        // Calculate velocity and position at impact.
        Vector3 impactVelocity =
            sphere.oldVelocity +
            sphere.acceleration * impactTime;

        Vector3 impactPosition =
            sphere.oldPosition +
            impactVelocity * impactTime;

        // Decompose velocity.
        Vector3 vParallel =
            Vector3.Project(impactVelocity, normal);

        Vector3 vPerpendicular =
            Vector3.ProjectOnPlane(impactVelocity, normal);

        // Resolve the bounce.
        Vector3 impactVelocityOut =
            vPerpendicular -
            sphere.CoR * vParallel;

        // Fast-forward through the remaining frame.
        float remainingTime = frameTime - impactTime;

        sphere.velocity =
            impactVelocityOut +
            sphere.acceleration * remainingTime;

        sphere.transform.position =
            impactPosition +
            sphere.velocity * remainingTime;

        // Correct any small penetration caused by numerical error.
        float finalDistance = Vector3.Dot(
            sphere.transform.position - transform.position,
            normal
        ) - sphere.radius;

        if (finalDistance < 0f)
        {
            sphere.transform.position -= normal * finalDistance;
        }
    }

    public bool isColliding(ICollidable other)
    {
        if (other is Sphere sphere)
        {
            Vector3 normal = Normal.normalized;

            Vector3 planeToSphere =
                sphere.transform.position - transform.position;

            float distance =
                Vector3.Dot(planeToSphere, normal) - sphere.radius;

            return distance < 0f;
        }

        return false;
    }
}
