using System.Collections;
using UnityEngine;

public class LIft_Down : MonoBehaviour
{
    public float moveDistance = 3f;   // Jarak gerak
    public float speed = 2f;          // Kecepatan
    public float delay = 0.5f;        // Delay di ujung

    private Vector2 startPos;
    private Vector2 downPos;
    private bool isActive = false;

    void Awake()
    {
        startPos = transform.position;
        downPos = startPos + Vector2.down * moveDistance;
    }

    public void ActivateLift()
    {
        if (isActive) return;
        isActive = true;
        StartCoroutine(MoveLoop());
    }

    IEnumerator MoveLoop()
    {
        while (true)
        {
            // ⬇️ TURUN DULU
            while (Vector2.Distance(transform.position, downPos) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    downPos,
                    speed * Time.deltaTime
                );
                yield return null;
            }

            yield return new WaitForSeconds(delay);

            // ⬆️ NAIK
            while (Vector2.Distance(transform.position, startPos) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    startPos,
                    speed * Time.deltaTime
                );
                yield return null;
            }

            yield return new WaitForSeconds(delay);
        }
    }

    // 🔥 PLAYER IKUT LIFT
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
