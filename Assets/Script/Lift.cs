using System.Collections;
using UnityEngine;

public class Lift : MonoBehaviour
{
    public float moveDistance = 3f;
    public float speed = 2f;
    public float delay = 0.5f;

    private Vector2 startPos;
    private bool isActive = false;

    void Awake()
    {
        startPos = transform.position;
    }

    public void ActivateLift()
    {
        if (isActive) return;
        isActive = true;
        StartCoroutine(MoveLoop());
    }

    IEnumerator MoveLoop()
    {
        Vector2 topPos = startPos + Vector2.up * moveDistance;

        while (true)
        {
            // ⬆️ NAIK
            while (Vector2.Distance(transform.position, topPos) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    topPos,
                    speed * Time.deltaTime
                );
                yield return null;
            }

            yield return new WaitForSeconds(delay);

            // ⬇️ TURUN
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
