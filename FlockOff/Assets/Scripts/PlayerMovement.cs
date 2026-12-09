using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;

    float horinzotalMove;
    float verticalMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(horinzotalMove * speed, verticalMove * speed);
    }

    public void Move(InputAction.CallbackContext callbackContext)
    {
        horinzotalMove = callbackContext.ReadValue<Vector2>().x;
        verticalMove = callbackContext.ReadValue<Vector2>().y;
    }
}
