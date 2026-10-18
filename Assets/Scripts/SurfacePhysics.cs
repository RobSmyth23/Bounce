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

// TODO: Use this plane normal and plane position when calculating
// the sphere's signed distance and Time of Impact.

