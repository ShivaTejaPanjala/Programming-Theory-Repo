using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;

public class GameUIHandler : MonoBehaviour
{
    public TMP_Text playerNameText;
    public TMP_Text distanceCounterText;
    public TMP_Text lifeDisplayText;
    public TMP_Text tryAgainText;
    public TMP_Text gameOverText;
    public TMP_Text bestScoreText;

    public GameObject gameOverPanel;

    public Transform player;
    public int playerLives = 3;

    public AudioSource hudMusic;
    public AudioSource tryAgainMusic;
    public AudioSource gameOverMusic;
    public AudioSource crashSound;

    public string menuSceneName = "Menu";

    private float startZ;
    private float bestDistance;

    private bool waitingForRestart = false;
    private bool gameOver = false;

    private Vector3 playerStartPosition;
    private Quaternion playerStartRotation;

    void Start()
    {
        if (player != null)
        {
            startZ = player.position.z;
            playerStartPosition = player.position;
            playerStartRotation = player.rotation;
        }

        gameOverPanel.SetActive(false);
        tryAgainText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);

        string playerName = PlayerPrefs.GetString("PLAYER_NAME", "Driver");
        playerNameText.text = "Player: " + playerName;

        bestDistance = GetBestScoreForPlayer(playerName);

        if (hudMusic != null)
            hudMusic.Play();

        UpdateLifeDisplay();
        UpdateBestScore();
    }

    void Update()
    {
        UpdateDistance();

        if (waitingForRestart && Input.GetKeyDown(KeyCode.R))
        {
            if (gameOver)
                RestartGame();
            else
                ResumeGame();
        }
    }

    void UpdateDistance()
    {
        if (player == null || gameOver)
            return;

        float distance = player.position.z - startZ;
        float km = distance / 100f;

        distanceCounterText.text = "Distance: " + km.ToString("0.00") + " km";

        if (km > bestDistance)
        {
            bestDistance = km;
            UpdateBestScore();
            SaveBestScore(bestDistance);
        }
    }

    void UpdateLifeDisplay()
    {
        lifeDisplayText.text = "Lives: " + playerLives;
    }

    void UpdateBestScore()
    {
        bestScoreText.text = "Best: " + bestDistance.ToString("0.00") + " km";
    }

    public void PlayerHit()
    {
        if (crashSound != null)
            crashSound.Play();

        playerLives--;
        UpdateLifeDisplay();

        StopAllMusic();

        Time.timeScale = 0f;

        if (playerLives > 0)
        {
            tryAgainText.gameObject.SetActive(true);

            if (tryAgainMusic != null)
                tryAgainMusic.Play();

            waitingForRestart = true;
        }
        else
        {
            ShowGameOver();
        }
    }

    void StopAllMusic()
    {
        if (hudMusic != null)
            hudMusic.Stop();

        if (tryAgainMusic != null)
            tryAgainMusic.Stop();

        if (gameOverMusic != null)
            gameOverMusic.Stop();
    }

    public void ResumeGame()
    {
        tryAgainText.gameObject.SetActive(false);

        StopAllMusic();

        if (hudMusic != null)
            hudMusic.Play();

        waitingForRestart = false;

        player.position = playerStartPosition;
        player.rotation = playerStartRotation;

        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        startZ = player.position.z;

        Time.timeScale = 1f;

        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc != null)
            pc.ResumeDriving();
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        tryAgainText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(true);

        if (gameOverMusic != null)
            gameOverMusic.Play();

        waitingForRestart = true;
        gameOver = true;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    float GetBestScoreForPlayer(string playerName)
    {
        string path = Application.persistentDataPath + "/profiles.json";

        if (!File.Exists(path))
            return 0f;

        string json = File.ReadAllText(path);
        PlayerProfileCollection data = JsonUtility.FromJson<PlayerProfileCollection>(json);

        if (data == null || data.profiles == null)
            return 0f;

        foreach (var p in data.profiles)
        {
            if (p.playerName == playerName)
                return p.bestScore;
        }

        return 0f;
    }

    void SaveBestScore(float score)
    {
        string path = Application.persistentDataPath + "/profiles.json";

        if (!File.Exists(path))
            return;

        string json = File.ReadAllText(path);
        PlayerProfileCollection data = JsonUtility.FromJson<PlayerProfileCollection>(json);

        if (data == null || data.profiles == null)
            return;

        string playerName = PlayerPrefs.GetString("PLAYER_NAME", "Driver");

        bool found = false;

        foreach (var p in data.profiles)
        {
            if (p.playerName == playerName)
            {
                if (score > p.bestScore)
                    p.bestScore = score;

                found = true;
            }
        }

        if (!found)
        {
            PlayerProfile newProfile = new PlayerProfile();
            newProfile.playerName = playerName;
            newProfile.bestScore = score;
            data.profiles.Add(newProfile);
        }

        string updated = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, updated);
    }
}