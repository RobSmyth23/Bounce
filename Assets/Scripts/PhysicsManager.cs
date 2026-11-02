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

    void Update()
    {
        for (int i = 0; i < allObjects.Count - 1; i++)
        {
            for (int j = i + 1; j < allObjects.Count; j++)
            {
                if (allObjects[i].isColliding(allObjects[j]))
                {
                    allObjects[i].ResolveCollision(allObjects[j]);
                    allObjects[j].ResolveCollision(allObjects[i]);
                }
            }
        }
    } }