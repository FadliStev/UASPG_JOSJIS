using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Result : MonoBehaviour
{
    public TMP_Text namaPlayer;
    public TMP_Text waktuPlayer;
    public TMP_Text bestNama;
    public TMP_Text bestWaktu;

    void Start()
    {
        LoadData();

        namaPlayer.text = GameData.playerName;
        waktuPlayer.text = GameData.currentTime.ToString("00:00.00");

        bestNama.text = GameData.bestName;
        bestWaktu.text = GameData.bestTime.ToString("00:00.00");
    }


    [Serializable]
    class SaveData
    {
        public string bestName;
        public float bestTime;
    }

    void LoadData()
    {
        string path = Application.persistentDataPath + "/save.json";
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        SaveData data = JsonUtility.FromJson<SaveData>(json);

        GameData.bestName = data.bestName;
        GameData.bestTime = data.bestTime;
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene(0);
    }

}
