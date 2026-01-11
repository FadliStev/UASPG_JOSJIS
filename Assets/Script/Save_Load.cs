using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Save_Load : MonoBehaviour
{
    public TMP_InputField inputNama;

    string path;

    void Awake()
    {
        path = Application.persistentDataPath + "/playerName.json";
    }

    [Serializable]
    class PlayerNameData
    {
        public string playerName;
    }

    // ===============================
    // SAVE NAMA
    // ===============================
    public void SaveName()
    {
        if (string.IsNullOrEmpty(inputNama.text)) return;

        PlayerNameData data = new PlayerNameData
        {
            playerName = inputNama.text
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        GameData.playerName = inputNama.text;
    }

    // ===============================
    // LOAD NAMA
    // ===============================
    public void LoadName()
    {
        if (!File.Exists(path)) return;

        string json = File.ReadAllText(path);
        PlayerNameData data = JsonUtility.FromJson<PlayerNameData>(json);

        inputNama.text = data.playerName;
        GameData.playerName = data.playerName;
    }

    // ===============================
    // START GAME
    // ===============================
    public void StartGame()
    {
        if (string.IsNullOrEmpty(inputNama.text)) return;

        GameData.playerName = inputNama.text;
        SceneManager.LoadScene(2);
    }

    // ===============================
    // DATA STRUCT
    // ===============================
    
}
