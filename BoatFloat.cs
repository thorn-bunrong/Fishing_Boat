using UnityEngine;

public class BoatFloat : MonoBehaviour
{
    public Transform[] floatPoints;

    public Transform water;

    public float floatForce = 30f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float waterHeight =
            water.position.y;

        foreach (Transform point in floatPoints)
        {
            float difference =
                waterHeight -
                point.position.y;

            if (difference > 0)
            {
                rb.AddForceAtPosition(
                    Vector3.up *
                    difference *
                    floatForce,
                    point.position,
                    ForceMode.Acceleration
                );
            }
        }
    }
}