using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rigidBody;
    [SerializeField] private float minSpeed = 5.0f;
    [SerializeField] private float acceleration = 10.0f;
    [SerializeField] private float downForce = 15.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

   
    void FixedUpdate()
    {
        if (rigidBody.linearVelocity.x < minSpeed)
        {
            rigidBody.AddForce(Vector2.right * acceleration);
        }

        if (Mouse.current.leftButton.isPressed)
        {
            rigidBody.AddForce(Vector2.down * downForce);
        }
    }
}
