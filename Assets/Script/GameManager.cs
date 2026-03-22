using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    
    private int score = 0;
    private int highScore = 0;
    
    void Start()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
            
        UpdateScoreText();
    }
    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreText();
        
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }
    
    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }
    
    public void GameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = "Score: " + score + "\nRecord: " + highScore;
            Time.timeScale = 0f;
        }
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Game");
    }
    
    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}