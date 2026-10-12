using UnityEngine;
using System.Collections.Generic;

public class PhysicsManager : MonoBehaviour
{
    public List<BallBounce> balls =
        new List<BallBounce>();

    public List<SurfacePhysics> planes =
        new List<SurfacePhysics>();


    List<ICollidable> allObjects;

    void Update()
    {
        // Sphere-plane collisions
        foreach (BallBounce ball in balls)
        {
            Sphere sphere =
                ball.GetComponent<Sphere>();

            foreach (SurfacePhysics plane in planes)
            {
                ball.ResolvePlaneCollision(
                    sphere,
                    plane);
            }
        }

        // Sphere-sphere collisions
        for (int i = 0; i < balls.Count; i++)
        {
            for (int j = i + 1; j < balls.Count; j++)
            {
                if( allObjects[i].isColliding(allObjects[j]))
                {
                    allObjects[i].resolveCollision with allObjects[j]
                Sphere sphere1 =
                    balls[i].GetComponent<Sphere>();

                Sphere sphere2 =
                    balls[j].GetComponent<Sphere>();

                balls[i].ResolveSphereCollision(
                    sphere1,
                    sphere2);
            }
        }
    }
}