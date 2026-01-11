using System.Collections;
using UnityEngine;

public class PeluruKiri : MonoBehaviour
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
                rb.AddForce(Vector2.left * bulletSpeed, ForceMode2D.Impulse);
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
