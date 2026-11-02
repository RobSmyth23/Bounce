using UnityEngine;

public interface ICollidable
{
    bool isColliding(ICollidable other);
    void ResolveCollision(ICollidable other);
}