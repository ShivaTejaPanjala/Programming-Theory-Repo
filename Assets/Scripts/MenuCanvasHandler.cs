using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;

public class MenuCanvasHandler : MonoBehaviour
{
    public TMP_InputField playerNameInput;
    public AudioSource menuMusic;
    public string mainSceneName = "Main Scene";

    private PlayerProfileCollection profileData = new PlayerProfileCollection();
    private string savePath;

    void Start()
    {
        savePath = Application.persistentDataPath + "/profiles.json";

        LoadProfilesFile();

        if (menuMusic != null)
        {
            menuMusic.loop = true;
            menuMusic.Play();
        }

        if (PlayerPrefs.HasKey("PLAYER_NAME"))
        {
            playerNameInput.text = PlayerPrefs.GetString("PLAYER_NAME");
        }
    }

    public void StartGame()
    {
        string name = playerNameInput.text;

        if (string.IsNullOrEmpty(name))
            name = "Driver";

        PlayerProfile profile = profileData.profiles.Find(p => p.playerName == name);

        if (profile == null)
        {
            profile = new PlayerProfile();
            profile.playerName = name;
            profile.bestScore = 0f;
            profileData.profiles.Add(profile);
            SaveProfilesFile();
        }

        PlayerPrefs.SetString("PLAYER_NAME", profile.playerName);
        PlayerPrefs.SetFloat("BEST_DISTANCE", profile.bestScore);
        PlayerPrefs.Save();

        if (menuMusic != null)
            menuMusic.Stop();

        SceneManager.LoadScene(mainSceneName);
    }

    public void LoadGame()
    {
        string name = playerNameInput.text;

        if (string.IsNullOrEmpty(name))
            name = "Driver";

        PlayerProfile profile = profileData.profiles.Find(p => p.playerName == name);

        if (profile == null)
        {
            profile = new PlayerProfile();
            profile.playerName = name;
            profile.bestScore = 0f;
            profileData.profiles.Add(profile);
            SaveProfilesFile();
        }

        PlayerPrefs.SetString("PLAYER_NAME", profile.playerName);
        PlayerPrefs.SetFloat("BEST_DISTANCE", profile.bestScore);
        PlayerPrefs.Save();

        if (menuMusic != null)
            menuMusic.Stop();

        SceneManager.LoadScene(mainSceneName);
    }

    public void ExitGame()
    {
        if (menuMusic != null)
            menuMusic.Stop();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void LoadProfilesFile()
    {
        if (!File.Exists(savePath))
            return;

        string json = File.ReadAllText(savePath);
        PlayerProfileCollection loaded = JsonUtility.FromJson<PlayerProfileCollection>(json);

        if (loaded != null && loaded.profiles != null)
            profileData = loaded;
    }

    void SaveProfilesFile()
    {
        string json = JsonUtility.ToJson(profileData, true);
        File.WriteAllText(savePath, json);
    }
}