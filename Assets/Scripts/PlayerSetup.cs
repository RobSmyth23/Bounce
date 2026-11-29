using UnityEngine;
using Unity.Netcode;

public class PlayerSetup : NetworkBehaviour
{
    [SerializeField] private Camera playerCamera;

    private AudioListener audioListener;

    public override void OnNetworkSpawn()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera != null)
        {
            playerCamera.enabled = IsOwner;

            audioListener = playerCamera.GetComponent<AudioListener>();

            if (audioListener != null)
                audioListener.enabled = IsOwner;
        }
    }
}