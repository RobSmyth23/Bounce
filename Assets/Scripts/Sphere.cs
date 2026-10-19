using UnityEngine;

public class Sphere : MonoBehaviour, ICollidable
{
    public float mass = 1f;
    public float radius = 0.5f;

    public Vector3 velocity;

    public Vector3 acceleration =
        new Vector3(0f, -9.81f, 0f);

    public float CoR = 0.8f;
    internal Vector3 oldVelocity;
    internal Vector3 oldPosition;
    public void ResolveCollision(ICollidable other)
    {
        throw new System.NotImplementedException();
    }

    public bool isColliding(ICollidable other)
    {
    if (other is SurfacePhysics) 
            return (other as SurfacePhysics).isColliding(this);  
    Sphere otherSphere = other as Sphere;
        return(Vector3.Distance(transform.position, otherSphere.transform.position) < radius + otherSphere.radius);
    }

    // TODO: Store previous position, velocity and collision distance
    // so Time of Impact (TOI) can be calculated between frames.

    void Update()
    {
        oldVelocity = velocity;
        velocity += acceleration * Time.deltaTime;
        oldPosition = transform.position;
        transform.position += velocity * Time.deltaTime;

        
    }
}