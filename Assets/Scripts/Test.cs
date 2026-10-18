using UnityEngine;

public class Test : MonoBehaviour
{
    public BallBounce ball1;
    public BallBounce ball2;

    // TODO: Test spheres with different masses and radii to check
    // collision responses and Time of Impact calculations.

    void Start()
    {
        ball1.GetComponent<Sphere>().mass = 2f;

        ball2.GetComponent<Sphere>().mass = 5f;
    }
}
