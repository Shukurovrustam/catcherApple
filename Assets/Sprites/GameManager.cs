using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI Elements")]
    public TMP_Text scoreText;       // Ball ko'rsatish uchun
    public GameObject gameOverText;  // Game Over xabari
    public GameObject restartButton; // Restart tugmasi

    private int score = 0;

    void Awake()
    {
        // Singleton pattern
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Ball qo‘shish funksiyasi
    public void AddScore(int value)
    {
        score += value;
        scoreText.text = "Score: " + score;
    }

    // Game Over funksiyasi
    public void GameOver()
    {
        gameOverText.SetActive(true);
        restartButton.SetActive(true);

        // UI ishlashi uchun EventSystem kerak bo‘ladi
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }

        Time.timeScale = 0f; // O'yinni to'xtatadi
        Debug.Log("Game Over!");
    }

    // O'yinni qayta boshlash
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
