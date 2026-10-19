using UnityEngine;

// TODO: Make sure the interface supports the collision checks
// required by PhysicsManager for all collidable object types.


public interface ICollidable
{
    bool isColliding(ICollidable other);
    void ResolveCollision(ICollidable other);
}