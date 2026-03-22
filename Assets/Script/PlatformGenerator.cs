using UnityEngine;
using System.Collections.Generic;

public class PlatformGenerator : MonoBehaviour
{
    [Header("Références")]
    public GameObject platformPrefab;
    public Transform player;
    
    [Header("Paramètres de génération")]
    public float platformWidth = 2.2f;
    public float minHeight = -2f;
    public float maxHeight = 2.5f;
    public float initialSpeed = 4f;
    
    [Header("Pièces (Bonus)")]
    public GameObject coinPrefab;
    [Range(0f, 1f)]
    public float coinSpawnChance = 0.25f;
    
    private float currentSpeed;
    private float lastPlatformX;
    private float lastPlatformY;
    private List<GameObject> activePlatforms = new List<GameObject>();
    private bool generationActive = true;
    
    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
            
        currentSpeed = initialSpeed;
        
        // Créer la plateforme de départ
        CreateStartingPlatform();
        
        // Génération MASSIVE au début (50 plateformes)
        for (int i = 0; i < 170; i++)
        {
            SpawnPlatform();
        }
        
        Debug.Log("PlatformGenerator prêt. Dernière position X: " + lastPlatformX);
    }
    
    void CreateStartingPlatform()
    {
        Vector2 startPosition = new Vector2(
            player.position.x,
            player.position.y - 2.2f
        );
        
        GameObject startPlatform = Instantiate(platformPrefab, startPosition, Quaternion.identity);
        startPlatform.transform.localScale = new Vector3(6f, 1f, 1f);
        
        BoxCollider2D collider = startPlatform.GetComponent<BoxCollider2D>();
        if (collider != null) collider.size = new Vector2(6f, 1f);
        
        Transform scoreTrigger = startPlatform.transform.Find("ScoreTrigger");
        if (scoreTrigger != null) scoreTrigger.localPosition = new Vector3(3f, 0f, 0f);
        
        Platform platformScript = startPlatform.GetComponent<Platform>();
        if (platformScript != null) platformScript.SetSpeed(currentSpeed);
        
        activePlatforms.Add(startPlatform);
        lastPlatformX = startPosition.x + 6f;
        lastPlatformY = startPosition.y;
    }
    
    void Update()
    {
        if (player == null || !generationActive) return;
        
        // Augmenter la vitesse
        currentSpeed += Time.deltaTime * 0.02f;
        
        // === GÉNÉRATION INFINIE ULTRA SIMPLE ===
        // Si la dernière plateforme est à moins de 20 unités devant le joueur
        if (lastPlatformX < player.position.x + 20f)
        {
            // Génère 5 plateformes d'un coup
            for (int i = 0; i < 5; i++)
            {
                SpawnPlatform();
            }
            Debug.Log("Génération de 5 plateformes, maintenant lastPlatformX = " + lastPlatformX);
        }
        
        // Mettre à jour la vitesse des plateformes
        activePlatforms.RemoveAll(item => item == null);
        foreach (GameObject platform in activePlatforms)
        {
            if (platform != null)
            {
                Platform platformScript = platform.GetComponent<Platform>();
                if (platformScript != null) platformScript.SetSpeed(currentSpeed);
            }
        }
    }
    
    void SpawnPlatform()
    {
        // Hauteur avec variation naturelle
        float rand = Random.value;
        float newHeight = lastPlatformY;
        
        if (rand < 0.4f) newHeight += Random.Range(0.8f, 2.2f);
        else if (rand < 0.8f) newHeight -= Random.Range(0.8f, 2.2f);
        else newHeight += Random.Range(-0.3f, 0.3f);
        
        newHeight = Mathf.Clamp(newHeight, minHeight, maxHeight);
        
        // Position de spawn
        Vector2 spawnPosition = new Vector2(lastPlatformX + platformWidth, newHeight);
        
        // Créer la plateforme
        GameObject newPlatform = Instantiate(platformPrefab, spawnPosition, Quaternion.identity);
        
        Platform platformScript = newPlatform.GetComponent<Platform>();
        if (platformScript != null) platformScript.SetSpeed(currentSpeed);
        
        activePlatforms.Add(newPlatform);
        lastPlatformX = spawnPosition.x;
        lastPlatformY = newHeight;
    
    }
    
    // Pour le débogage visuel
    void OnDrawGizmos()
    {
        if (player != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(new Vector3(player.position.x + 20f, -10f, 0f), 
                           new Vector3(player.position.x + 20f, 10f, 0f));
        }
    }
}