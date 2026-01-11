using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public Transform player;
    public float smoothSpeed = 5f;
    public Vector3 offset = new Vector3(0, 1, -10);

    void LateUpdate()
    {
        if (!player) return;

        Vector3 target = player.position + offset;
        Vector3 smoothPos = Vector3.Lerp(transform.position, target, smoothSpeed * Time.deltaTime);

        // Z dikunci agar kamera tetap 2D
        transform.position = new Vector3(smoothPos.x, smoothPos.y, offset.z);
    }
}
