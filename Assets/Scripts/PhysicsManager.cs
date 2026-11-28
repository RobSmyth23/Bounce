using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    public List<SurfacePhysics> planes = new List<SurfacePhysics>();

    List<ICollidable> allObjects;

    void Start()
    {
        var allObjectsOne = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        allObjects = allObjectsOne.OfType<ICollidable>().ToList();


    }

    void LateUpdate()
    {
        float frameTime = Time.deltaTime;

        for (int i = 0; i < allObjects.Count - 1; i++)
        {
            if (allObjects[i] is Sphere sphereI &&
                (sphereI.isHeld || sphereI.isStatic))
                continue;

            for (int j = i + 1; j < allObjects.Count; j++)
            {
                if (allObjects[j] is Sphere sphereJ &&
                    (sphereJ.isHeld || sphereJ.isStatic))
                    continue;

                // Sphere against sphere.
                if (allObjects[i] is Sphere firstSphere &&
                    allObjects[j] is Sphere secondSphere)
                {
                    firstSphere.ResolveSphereCollisionTOI(
                        secondSphere,
                        frameTime
                    );
                }
                // Sphere against plane.
                else if (allObjects[i] is Sphere sphere &&
                         allObjects[j] is SurfacePhysics plane)
                {
                    if (sphere.isColliding(plane))
                        plane.ResolveCollision(sphere);
                }
                else if (allObjects[i] is SurfacePhysics plane2 &&
                         allObjects[j] is Sphere sphere2)
                {
                    if (sphere2.isColliding(plane2))
                        plane2.ResolveCollision(sphere2);
                }
            }
        }
    }
}