using UnityEngine;

public class ScoreTrigger : MonoBehaviour
{
    private bool scored = false;
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!scored && other.CompareTag("Player"))
        {
            scored = true;
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.AddScore(1);
                Debug.Log("Score +1 !");
            }
        }
    }
}