using UnityEngine;

public class Test : MonoBehaviour
{
    public BallBounce ball1;
    public BallBounce ball2;

    void Start()
    {
        ball1.GetComponent<Sphere>().mass = 2f;

        ball2.GetComponent<Sphere>().mass = 5f;
    }
}