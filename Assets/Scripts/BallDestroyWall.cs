using UnityEngine;
using Unity.Netcode;

public class BallDestroyWall : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only the server can delete networked balls.
        if (NetworkManager.Singleton == null ||
            !NetworkManager.Singleton.IsServer)
        {
            return;
        }

        // Find the Sphere component on the ball.
        Sphere ball = other.GetComponentInParent<Sphere>();

        if (ball == null)
            return;

        NetworkObject ballObject =
            ball.GetComponent<NetworkObject>();

        if (ballObject == null || !ballObject.IsSpawned)
            return;

        Debug.Log("Ball hit Wall2. Despawning: " + ball.name);

        ballObject.Despawn(true);
    }
}
