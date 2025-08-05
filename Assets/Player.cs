using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;

    [Header("Movement details")] [SerializeField]
    private float moveSpeed = 8f;

    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private bool facingRight = true;

    // ground detection
    [Header("Collision details")] [SerializeField]
    private float groundCheckDistance;

    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private bool isGrounded;
    private Animator animator; // get the player
    private float xInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    private void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovement();
        HandleAnimations();
        HandleJump();
        HandleFlip();
    }

    // Called by Unity in the editor (and during Play mode if gizmos are enabled)
    // Used to draw debug visuals in the Scene view
    private void OnDrawGizmos()
    {
        // Draws a straight line in the Scene view
        // The line starts at the GameObject's position (transform.position)
        // and ends at a point groundCheckDistance units below it on the Y axis
        Gizmos.DrawLine(
            transform.position, // Start point of the line
            transform.position + new Vector3(0, -groundCheckDistance) // End point of the line (downward offset)
        );
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space)) Jump();
    }

    private void Jump()
    {
        if (isGrounded)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    private void HandleMovement()
    {
        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleInput()
    {
        xInput = Input.GetAxis("Horizontal");
    }

    private void HandleAnimations()
    {
        var isMoving = rb.linearVelocity.x != 0;
        animator.SetBool("isMoving", isMoving);
    }

    //[ContextMenu("Flip")]
    private void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
    }

    private void HandleFlip()
    {
        if (rb.linearVelocity.x > 0 && !facingRight)
            Flip();
        else if (rb.linearVelocity.x < 0 && facingRight) Flip();
    }
}