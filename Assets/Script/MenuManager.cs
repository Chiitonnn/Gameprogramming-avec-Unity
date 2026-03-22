using UnityEngine;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public Button playButton;
    public Button quitButton;
    public Text highScoreText;
    
    void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(PlayGame);
            
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);
            
        // Afficher le high score
        if (highScoreText != null)
        {
            int highScore = PlayerPrefs.GetInt("HighScore", 0);
            highScoreText.text = "Record: " + highScore;
        }
    }
    
    public void PlayGame()
    {
        SceneManager.LoadScene("Game");
    }
    
    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}