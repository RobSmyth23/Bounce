
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Netcode;

public class PhysicsManager : MonoBehaviour
{
    public List<SurfacePhysics> planes = new List<SurfacePhysics>();

    private List<ICollidable> allObjects;

    void Start()
    {
        RefreshCollidables();
    }

    public void RefreshCollidables()
    {
        var allObjectsOne = Object.FindObjectsByType<MonoBehaviour>(
            FindObjectsSortMode.None
        );

        allObjects = allObjectsOne
            .OfType<ICollidable>()
            .ToList();
    }

    void LateUpdate()
    {
        // Only the server calculates collisions during multiplayer.
        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.IsListening &&
            !NetworkManager.Singleton.IsServer)
        {
            return;
        }

        if (allObjects == null)
            return;

        // Remove destroyed Unity objects from the collision list.
        allObjects.RemoveAll(obj =>
        {
            if (obj == null)
                return true;

            if (obj is MonoBehaviour behaviour && behaviour == null)
                return true;

            return false;
        });

        float frameTime = Time.deltaTime;

        for (int i = 0; i < allObjects.Count - 1; i++)
        {
            if (allObjects[i] == null)
                continue;

            if (allObjects[i] is Sphere sphereI &&
                (sphereI.isHeld.Value || sphereI.isStatic))
                continue;

            for (int j = i + 1; j < allObjects.Count; j++)
            {
                if (allObjects[j] == null)
                    continue;

                if (allObjects[j] is Sphere sphereJ &&
                    (sphereJ.isHeld.Value || sphereJ.isStatic))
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
                    {
                        plane.ResolveCollision(sphere);
                    }
                }
                else if (allObjects[i] is SurfacePhysics plane2 &&
                         allObjects[j] is Sphere sphere2)
                {
                    if (sphere2.isColliding(plane2))
                    {
                        plane2.ResolveCollision(sphere2);
                    }
                }
            }
        }
    }
}
