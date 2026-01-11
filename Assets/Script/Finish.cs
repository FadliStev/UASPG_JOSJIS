using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Finish : MonoBehaviour
{
    public TMP_Text timerText;

    float timer;
    bool running = true;

    string path;

    void Start()
    {
        path = Application.persistentDataPath + "/save.json";
    }

    // ===============================
    // DATA STRUCT
    // ===============================
    [Serializable]
    class SaveData
    {
        public string bestName;
        public float bestTime;
    }

    void Update()
    {
        if (!running) return;

        timer += Time.deltaTime;
        timerText.text = FormatTime(timer);
    }

    // ===============================
    // DETEKSI FINISH
    // ===============================
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!running) return;

        if (other.CompareTag("Finish"))
        {
            FinishGame();
        }
    }

    // ===============================
    // FINISH GAME
    // ===============================
    void FinishGame()
    {
        running = false;

        GameData.currentTime = timer;

        LoadData();
        CheckBestTime();
        SaveDataAutomatis();

        SceneManager.LoadScene(3);
    }

    // ===============================
    // BEST TIME LOGIC
    // ===============================
    void CheckBestTime()
    {
        if (GameData.bestTime <= 0 || timer < GameData.bestTime)
        {
            GameData.bestTime = timer;
            GameData.bestName = GameData.playerName;
        }
    }

    // ===============================
    // SAVE / LOAD
    // ===============================
    void SaveDataAutomatis()
    {
        SaveData data = new SaveData
        {
            bestName = GameData.bestName,
            bestTime = GameData.bestTime
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
    }

    void LoadData()
    {
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        GameData.bestName = data.bestName;
        GameData.bestTime = data.bestTime;
    }

    // ===============================
    // FORMAT TIME
    // ===============================
    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        float seconds = time % 60f;
        return $"{minutes:00}:{seconds:00.00}";
    }

   
}
