using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D rb;
    // public Collider2D[] enemyColliders // debug: check for enemy attacks;

    [Header("Movement details")] [SerializeField]
    public float moveSpeed = 8f;

    public float jumpForce = 12f;
    [SerializeField] private bool facingRight = true;


    [Header("Collision details")] [SerializeField]
    private float groundCheckDistance;

    [SerializeField] private LayerMask whatIsGround;

    [Header("Attack details")] [SerializeField]
    private float attackRadius;

    [SerializeField] private LayerMask whatIsEnemy;
    [SerializeField] private Transform attackPoint; // this will be an empty object
    public bool isGrounded; // ground detection flag

    [Range(0, 1)] public float inAirMultiplier = 0.7f; // reduce horizontal speed in air

    // movement and attack event related variable
    private bool canJump = true;
    private bool canMove = true;


    // state related variables
    private StateMachine stateMachine;
    private float xInput;

    // set up new input system
    public PlayerInputSet input { get; private set; }
    public Animator animator { get; private set; } // get the player

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }

    public Vector2 moveInput { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();


        // state related initialization
        stateMachine = new StateMachine();

        input = new PlayerInputSet(); // new input system 
        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
    }

    // initialize state machine 
    private void Start()
    {
        stateMachine.Initialize(idleState);
    }

    // Update is called once per frame
    private void Update()
    {
        HandleCollision();
        // HandleInput();
        // HandleMovement();
        // HandleAnimations();
        // HandleFlip();

        // update state machine
        stateMachine.UpdateActiveState();
    }

    // register new input system
    private void OnEnable()
    {
        input.Enable();


        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;
    }

    private void OnDisable()
    {
        input.Disable();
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

        Gizmos.DrawWireSphere(attackPoint.position, attackRadius); // measuring the attack range
    }

    // callback events for move and attack
    public void EnableMovementAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }

    // callback events for attack
    public void DamageEnemies()
    {
        var enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
        // enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
        foreach (var enemy in enemyColliders) enemy.GetComponent<Enemy>().TakeDamage();
    }

    private void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
    }

    private void HandleMovement()
    {
        if (canMove)
            rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
        else
            // prevent sliding (caused from frictionless material) when in attack mode
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private void HandleInput()
    {
        xInput = Input.GetAxis("Horizontal");
        if (Input.GetKeyDown(KeyCode.Space)) TryToJump();
        if (Input.GetKeyDown(KeyCode.Mouse0)) TryToAttack();
    }


    private void TryToJump()
    {
        if (isGrounded && canJump)
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private void TryToAttack()
    {
        if (isGrounded) animator.SetTrigger("attack");
    }

    private void HandleAnimations()
    {
        // animation parameters 
        animator.SetFloat("xVelocity", rb.linearVelocity.x); // transit to move state
        animator.SetFloat("yVelocity", rb.linearVelocity.y); // transit to jump/fall state
        animator.SetBool("isGrounded", isGrounded); // conditional check of move or jump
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

    public void SetVelocity(float xVelocity, float yVelocity)
    {
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip();
    }
}