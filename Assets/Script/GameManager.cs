using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI")]
    public GameObject gameOverPanel;

    [Header("Music")]
    public AudioClip bgmClip;
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        gameOverPanel.SetActive(false);

        // 🔊 AMBIL AUDIOSOURCE
        audioSource = GetComponent<AudioSource>();

        // ▶ MAIN MUSIK SEPERTI PLAYERCONTROLLER
        if (audioSource != null && bgmClip != null)
        {
            audioSource.clip = bgmClip;
            audioSource.loop = true;   // 🔁 ulang terus
            audioSource.Play();
        }
    }

    // DIPANGGIL SAAT GAME OVER
    public void GameOver()
    {
        gameOverPanel.SetActive(true);

        // ⏸ PAUSE MUSIK
        if (audioSource != null)
            audioSource.Pause();

        Time.timeScale = 0f;
    }

    // DIPANGGIL BUTTON RESTART
    public void RestartGame()
    {
        Time.timeScale = 1f;

        // ▶ LANJUTKAN MUSIK
        if (audioSource != null)
            audioSource.Play();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
