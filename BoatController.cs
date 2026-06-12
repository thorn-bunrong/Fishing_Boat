using UnityEngine;

public class BoatController : MonoBehaviour
{
    public float enginePower = 2000f;
    public float turnPower = 200f;
    public float maxSpeed = 15f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("No Rigidbody found!");
        }
    }

    void FixedUpdate()
    {
        float move = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        Debug.Log("Move: " + move);

        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            rb.AddForce(
                transform.forward *
                move *
                enginePower,
                ForceMode.Force
            );
        }

        rb.AddTorque(
            Vector3.up *
            turn *
            turnPower,
            ForceMode.Force
        );
    }
}