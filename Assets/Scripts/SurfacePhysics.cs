using UnityEngine;

public class SurfacePhysics : MonoBehaviour
{
    public Vector3 Normal
    {
        get
        {
            return transform.up;
        }
    }
}