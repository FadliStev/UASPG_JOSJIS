using UnityEngine;

public class CekTabrak : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 🔴 KENA PLAYER (OLEH PELURU)
        if (other.CompareTag("Player"))
        {
            Destroy(other.gameObject);   // Player hilang
            Destroy(gameObject);         // Peluru hilang
            GameManager.Instance.GameOver();
            return;
        }


        // 🧱 PELURU KENA WALL
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);         // Peluru saja yang hilang
        }
    }
}
