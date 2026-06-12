using UnityEngine;

public class WaterWave : MonoBehaviour
{
    public float amplitude = 0.5f;
    public float speed = 1f;

    void Update()
    {
        transform.position =
            new Vector3(
                0,
                Mathf.Sin(Time.time * speed)
                * amplitude,
                0
            );
    }
}