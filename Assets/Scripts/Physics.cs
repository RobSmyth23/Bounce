using UnityEngine;

public static class Physics
{
    public static Vector3 Parallel(Vector3 v, Vector3 n)
    {
        Vector3 n_norm = n.normalized;
        return Vector3.Dot(v, n_norm) * n_norm;

    }
    public static Vector3 perpendicular(Vector3 v, Vector3 n)
    {
        return v - Parallel(v, n);
    }

    }
