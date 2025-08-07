using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameObject gameOverPanel;
    private int lives = 3;

    [Header("Scene Transition")]
    public float delayBeforeReturnToMenu = 2f; // seconds
    public string menuSceneName = "MenuScene";  // change to your menu scene name

    void Awake() => instance = this;

    // public void LoseLife()
    // {
    //     lives--;
    //     if (lives <= 0)
    //     {
    //         GameOver();
    //     }
    // }

    public void GameOver()
    {
        Time.timeScale = 0;
        gameOverPanel.SetActive(true);
        StartCoroutine(ReturnToMenuAfterDelay());
    }

    private IEnumerator ReturnToMenuAfterDelay()
    {
        // Wait while unscaled time (because Time.timeScale is 0)
        yield return new WaitForSecondsRealtime(delayBeforeReturnToMenu);
        
        Time.timeScale = 1f; // reset time scale
        SceneManager.LoadScene("MenuScene");
    }
}


