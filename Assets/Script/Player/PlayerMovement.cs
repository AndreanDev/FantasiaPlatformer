using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] 
    private float playerSpeed = 5f;

    [SerializeField]
    private float jumpForce = 10f;

    private bool movingLeft = false;
    private bool movingRight = false;

    private PlayerAnimation playerAnimation;
    private Rigidbody2D rb;
    private bool isGrounded = false; // true if player is touching ground

    void Start()
    {
        playerAnimation = GetComponent<PlayerAnimation>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        bool isMoving = false; // track if player is moving horizontally

        // Move Left
        if (Input.GetKey(KeyCode.A))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(-playerSpeed, rb.linearVelocity.y);
                MoveLeft();
                isMoving = true;
            }
        }

        // Move Right
        if (Input.GetKey(KeyCode.D))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(playerSpeed, rb.linearVelocity.y);
                MoveRight();
                isMoving = true;
            }
        }

        // Jump
        if ((Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.Space)) && isGrounded)
        {
            Jump();
        }

        // If not moving horizontally and grounded, play idle
        if (!isMoving && isGrounded)
        {
            Idle();
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); // stop horizontal movement
        }

        // Optional: play fall animation if falling
        if (!isGrounded && rb.linearVelocity.y < 0)
        {
            Fall();
        }
    }

    public void MoveRight()
    {
        movingRight = true;
        movingLeft = false;
        playerAnimation.RunRightAnimation();
    }

    public void MoveLeft()
    {
        movingLeft = true;
        movingRight = false;
        playerAnimation.RunLeftAnimation();
    }

    public void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

        if (movingLeft)
        {
            playerAnimation.JumpLeftAnimation();    
        }
        else if (movingRight)
        {
            playerAnimation.JumpRightAnimation();
        }
        
        isGrounded = false; // player is now in the air
    }

    public void Idle()
    {
        if (movingLeft)
        {
            playerAnimation.IdleLeftAnimation();
        }
        else if (movingRight)
        {
            playerAnimation.IdleRightAnimation();
        }
    }

    public void Fall()
    {
        playerAnimation.FallAnimation();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
}
