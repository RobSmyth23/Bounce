using UnityEngine;

public class Sphere : MonoBehaviour
{
    public float mass = 1f;
    public float radius = 0.5f;

    public Vector3 velocity;

    public Vector3 acceleration =
        new Vector3(0f, -9.81f, 0f);

    public float CoR = 0.8f;
    // TODO: Store previous position, velocity and collision distance
    // so Time of Impact (TOI) can be calculated between frames.

    void Update()
    {
        velocity += acceleration * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
    }
}