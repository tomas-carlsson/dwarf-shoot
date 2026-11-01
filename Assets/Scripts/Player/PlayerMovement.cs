using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 8f;
    public Rigidbody2D rb;

    private bool isGrounded = false;

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");

        rb.linearVelocityX = horizontal * speed;

        if(Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocityY = jumpForce;
            isGrounded = false;
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
