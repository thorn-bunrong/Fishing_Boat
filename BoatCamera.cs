using UnityEngine;

public class BoatCamera : MonoBehaviour
{
    public Transform target;

    public Vector3 offset =
        new Vector3(0,6,-12);

    public float smoothSpeed = 5f;

    void LateUpdate()
    {
        Vector3 desired =
            target.TransformPoint(offset);

        transform.position =
            Vector3.Lerp(
                transform.position,
                desired,
                smoothSpeed * Time.deltaTime
            );

        transform.LookAt(
            target.position +
            Vector3.up * 2f
        );
    }
}