using UnityEngine;

public class Background : MonoBehaviour
{
    [Header("Target Camera")]
    public Transform cameraTarget;   // drag Main Camera ke sini

    private Vector3 offset;

    void Start()
    {
        if (cameraTarget == null)
        {
            Debug.LogError("Camera BELUM di-assign ke Background");
            enabled = false;
            return;
        }

        // Simpan jarak awal background ke kamera
        offset = transform.position - cameraTarget.position;
    }

    void LateUpdate()
    {
        // Ikuti kamera (biasanya hanya X untuk side scroller)
        transform.position = new Vector3(
            cameraTarget.position.x + offset.x,
            transform.position.y,
            transform.position.z
        );
    }
}
