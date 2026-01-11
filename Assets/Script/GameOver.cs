using UnityEngine;

public class GameOver : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // 🔴 KENA OBJEK GAME OVER
        if (other.CompareTag("Game Over"))
        {
            // Hilangkan player
            Destroy(gameObject);

            // Panggil Game Over
            GameManager.Instance.GameOver();
        }
    }
}
