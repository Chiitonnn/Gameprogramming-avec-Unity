using UnityEngine;

public class Platform : MonoBehaviour
{
    private float speed = 5f;
    
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }
    
    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
    
    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}