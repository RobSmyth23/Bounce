using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PhysicsManager : MonoBehaviour
{
    public List<BallBounce> balls =
        new List<BallBounce>();

    public List<SurfacePhysics> planes =
        new List<SurfacePhysics>();


    // TODO: Initialise and populate this list "ICollidable<> allObjects" with collidable objects,
    // then use it to coordinate collision detection and resolution.
    List<ICollidable> allObjects;

    void Start()
    {
        var allObjectsOne = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        allObjects = allObjectsOne.OfType<ICollidable>().ToList();


        // Populate a list of collidable objects so generic collision
        // queries can be performed. For now this contains the balls
        // (sphere-sphere collisions). If you add other collidable
        // types later, include them here as well.

    }

    void Update()
    { 
        
        // Sphere-sphere collisions
        for (int i = 0; i < balls.Count - 1; i++)
        {
            for (int j = i + 1; j < balls.Count; j++)
            {
                if (allObjects[i].isColliding(allObjects[j]))
                {
                  allObjects[i].ResolveCollision(allObjects[j]);
                    //Sphere sphere1 =
                    //    balls[i].GetComponent<Sphere>();

                    //Sphere sphere2 =
                    //    balls[j].GetComponent<Sphere>();

                    //balls[i].ResolveSphereCollision(
                    //    sphere1,
                    //    sphere2);
                }
            }
        }
    } }