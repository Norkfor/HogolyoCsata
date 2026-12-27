using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    void LateUpdate()
    {
        Vector3 celPoz = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, celPoz, smoothSpeed * Time.deltaTime);
    }
}
