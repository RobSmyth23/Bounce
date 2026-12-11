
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
                // Sphere against plane, regardless of list order.
                else
                {
                    Sphere sphere =
                        allObjects[i] as Sphere ??
                        allObjects[j] as Sphere;

                    SurfacePhysics plane =
                        allObjects[i] as SurfacePhysics ??
                        allObjects[j] as SurfacePhysics;

                    if (sphere != null &&
                        plane != null &&
                        sphere.isColliding(plane))
                    {
                        plane.ResolveCollision(sphere);
                    }
                }
            }
        }
    }
}
