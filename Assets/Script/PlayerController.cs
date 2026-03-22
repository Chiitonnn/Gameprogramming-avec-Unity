using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Paramètres de saut")]
    public float jumpForce = 14f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private Animator anim;
    private bool isGrounded;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        
        // Bloque le mouvement horizontal et la rotation
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
    }
    
    void Update()
    {
        // Détection du sol
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // Saut
        if (Input.anyKeyDown && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        
        // Mise à jour de l'Animator
        if (anim != null)
        {
            // Vitesse horizontale (pour Idle / Run)
            float horizontalSpeed = Mathf.Abs(rb.linearVelocity.x);
            anim.SetFloat("speed", horizontalSpeed);
            
            // État au sol / en l'air
            anim.SetBool("isGrounded", isGrounded);
            
            // Vélocité verticale (pour transition de saut)
            anim.SetFloat("yVelocity", rb.linearVelocity.y);
        }
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}