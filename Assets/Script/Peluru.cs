using System.Collections;
using UnityEngine;

public class Peluru : MonoBehaviour
{
    [Header("Bullet")]
    public GameObject bulletPrefab;
    public float bulletSpeed = 8f;

    [Header("Spawn")]
    public float spawnInterval = 1.5f;

    private bool isActive = false;

    public void ActivateShooter()
    {
        if (isActive) return;
        isActive = true;
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            GameObject bullet = Instantiate(
                bulletPrefab,
                transform.position,
                Quaternion.identity
            );

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.right * bulletSpeed; // ? BENAR
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
