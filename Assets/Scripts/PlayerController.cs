using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private AudioSource audioSource;
    private Rigidbody2D rigidBody;

    [SerializeField] private AudioClip diveSound;
    
    [SerializeField] private float minSpeed = 5.0f;
    [SerializeField] private float acceleration = 10.0f;
    [SerializeField] private float downForce = 15.0f;
    
    [SerializeField] private float maxLandingAngle = 40f;
    [SerializeField] private float minImpactSpeed = 5f;
    
    [SerializeField] private GameManager gameManager;
    
    
    private Vector2 previousVelocity;
    private bool isDead = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isDead || !gameManager.gameStarted)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            audioSource.PlayOneShot(diveSound);
        }
    }
   
    void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }
        
        if (rigidBody.linearVelocity.x < minSpeed)
        {
            rigidBody.AddForce(Vector2.right * acceleration);
        }

        if (Mouse.current.leftButton.isPressed)
        {
            rigidBody.AddForce(Vector2.down * downForce);
        }
        if (gameObject.transform.position.x >= 2 && rigidBody.linearVelocity.x <= 0)
        {
            Die();
        }
        
        previousVelocity = rigidBody.linearVelocity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
    
        float landingAngle = 90f - Vector2.Angle(-previousVelocity, collision.GetContact(0).normal);

        if (!collision.collider.CompareTag("Terrain") && isDead)
        {
            return;
        }
        
        if (landingAngle > maxLandingAngle && previousVelocity.magnitude > minImpactSpeed)
        { 
            Die();
        }   
    }

    void Die()
    {
        isDead = true;
        Debug.Log("dead");
        
        rigidBody.linearVelocity = Vector2.zero;
        rigidBody.angularVelocity = 0f;
        rigidBody.simulated = false;

        gameManager.GameOver();
    }
}
