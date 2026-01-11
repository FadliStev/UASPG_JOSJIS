using TMPro;
using UnityEngine;

public class Stopwatch : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    private float time;
    private bool running = true;

    void Update()
    {
        if (!running) return;

        time += Time.deltaTime;
        ShowTime(time);
    }

    void ShowTime(float t)
    {
        int min = Mathf.FloorToInt(t / 60);
        int sec = Mathf.FloorToInt(t % 60);
        int ms = Mathf.FloorToInt((t * 100) % 100);

        timerText.text = $"{min:00}:{sec:00}:{ms:00}";
    }

    public float StopTimer()
    {
        running = false;
        return time;
    }
}
