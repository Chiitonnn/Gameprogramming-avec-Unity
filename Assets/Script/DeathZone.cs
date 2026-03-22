using UnityEngine;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Quelque chose est entré dans la DeathZone : " + other.name);
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("C'est le joueur ! Game Over !");
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
            else
            {
                Debug.LogError("GameManager introuvable !");
            }
        }
    }
}