using UnityEngine;
using Unity.Netcode;

public class Sphere : NetworkBehaviour, ICollidable
{
    public float mass = 1f;
    public float radius = 0.5f;
    public bool isStatic = false;

    public NetworkVariable<bool> isHeld = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // Stores and synchronises the ball colour.
    public NetworkVariable<Color> ballColor = new NetworkVariable<Color>(
        Color.white,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private Renderer ballRenderer;
    private MaterialPropertyBlock propertyBlock;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    public Vector3 velocity;

    public Vector3 acceleration =
        new Vector3(0f, -9.81f, 0f);

    public float CoR = 0.8f;
    internal Vector3 oldVelocity;
    internal Vector3 oldPosition;

    public override void OnNetworkSpawn()
    {
        ballRenderer = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        ballColor.OnValueChanged += OnBallColorChanged;

        ApplyBallColor(ballColor.Value);
    }

    public override void OnNetworkDespawn()
    {
        ballColor.OnValueChanged -= OnBallColorChanged;
    }

    private void OnBallColorChanged(Color previous, Color current)
    {
        ApplyBallColor(current);
    }

    private void ApplyBallColor(Color color)
    {
        if (ballRenderer == null)
            ballRenderer = GetComponent<Renderer>();

        if (ballRenderer == null)
            return;

        if (propertyBlock == null)
            propertyBlock = new MaterialPropertyBlock();

        ballRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor(BaseColorID, color);

        ballRenderer.SetPropertyBlock(propertyBlock);
    }

    public bool isColliding(ICollidable other)
    {
        if (other is SurfacePhysics)
            return (other as SurfacePhysics).isColliding(this);

        Sphere otherSphere = other as Sphere;

        return Vector3.Distance(
            transform.position,
            otherSphere.transform.position
        ) < radius + otherSphere.radius;
    }

    void Update()
    {
        if (IsSpawned && !IsServer)
            return;

        if (isStatic || isHeld.Value)
            return;

        oldVelocity = velocity;
        velocity += acceleration * Time.deltaTime;
        oldPosition = transform.position;
        transform.position += velocity * Time.deltaTime;
    }

    public void ResolveCollision(ICollidable other)
    {
        if (other is Sphere otherSphere)
        {
            ResolveSphereCollision(this, otherSphere);
        }
        else if (other is SurfacePhysics plane)
        {
            plane.ResolveCollision(this);
        }
    }

    public void ResolveSphereCollisionTOI(
        Sphere other,
        float frameTime)
    {
        if (other == null || frameTime <= 0f)
            return;

        // Calculate separation at the beginning of the frame.
        float d0 =
            Vector3.Distance(oldPosition, other.oldPosition)
            - (radius + other.radius);

        // Calculate separation at the end of the frame.
        float d1 =
            Vector3.Distance(transform.position, other.transform.position)
            - (radius + other.radius);

        // Only process a new collision crossing.
        if (d0 <= 0f || d1 > 0f)
            return;

        // Calculate the rate at which the gap is closing.
        float dropSpeed = (d1 - d0) / frameTime;

        if (dropSpeed >= 0f)
            return;

        // Calculate Time of Impact.
        float impactTime = -d0 / dropSpeed;

        if (impactTime < 0f || impactTime > frameTime)
            return;

        // Calculate both spheres' velocities at impact.
        Vector3 velocity1AtImpact =
            oldVelocity + acceleration * impactTime;

        Vector3 velocity2AtImpact =
            other.oldVelocity +
            other.acceleration * impactTime;

        // Calculate both spheres' positions at impact.
        Vector3 position1AtImpact =
            oldPosition + velocity1AtImpact * impactTime;

        Vector3 position2AtImpact =
            other.oldPosition + velocity2AtImpact * impactTime;

        // Move both spheres to their impact positions.
        transform.position = position1AtImpact;
        other.transform.position = position2AtImpact;

        // Set their impact velocities.
        velocity = velocity1AtImpact;
        other.velocity = velocity2AtImpact;

        // Resolve the collision using the existing
        // conservation-of-momentum calculations.
        ResolveSphereCollision(this, other);

        // Calculate the time remaining in this frame.
        float remainingTime = frameTime - impactTime;

        // Fast-forward sphere 1.
        velocity += acceleration * remainingTime;
        transform.position += velocity * remainingTime;

        // Fast-forward sphere 2.
        other.velocity +=
            other.acceleration * remainingTime;

        other.transform.position +=
            other.velocity * remainingTime;
    }

    public void ResolveSphereCollision(
        Sphere sphere1,
        Sphere sphere2)
    {
        Vector3 n =
            (sphere2.transform.position -
             sphere1.transform.position).normalized;

        float approachingSpeed =
            Vector3.Dot(
                sphere2.velocity -
                sphere1.velocity,
                n);

        if (approachingSpeed > 0)
            return;

        Vector3 v1Parallel =
            Vector3.Project(sphere1.velocity, n);

        Vector3 v1Perpendicular =
            sphere1.velocity - v1Parallel;

        Vector3 v2Parallel =
            Vector3.Project(sphere2.velocity, n);

        Vector3 v2Perpendicular =
            sphere2.velocity - v2Parallel;

        Vector3 v1ParallelOut =
        (
            (sphere1.mass - sphere2.mass) * v1Parallel
            +
            2f * sphere2.mass * v2Parallel
        )
        /
        (sphere1.mass + sphere2.mass);

        Vector3 v2ParallelOut =
        (
            (sphere2.mass - sphere1.mass) * v2Parallel
            +
            2f * sphere1.mass * v1Parallel
        )
        /
        (sphere1.mass + sphere2.mass);

        sphere1.velocity =
            sphere1.CoR * v1ParallelOut +
            v1Perpendicular;

        sphere2.velocity =
            sphere2.CoR * v2ParallelOut +
            v2Perpendicular;

        float overlap =
            (sphere1.radius + sphere2.radius) -
            Vector3.Distance(
                sphere1.transform.position,
                sphere2.transform.position);

        sphere1.transform.position -= n * overlap * 0.5f;
        sphere2.transform.position += n * overlap * 0.5f;
    }
}
