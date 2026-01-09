using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public Rigidbody2D rb;
    [SerializeField] private bool facingRight = true;

    [Header("Collision detection")] public LayerMask whatIsGround;

    [SerializeField] private float groundCheckDistance;
    [SerializeField] private Transform groundCheck; // separate field for checking if standing on ground
    [SerializeField] private float wallCheckDistance; // for checking distance from wall
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform secondaryWallCheck;


    // attacking enermy
    [SerializeField] private Transform attackPoint; // this will be an empty object
    [SerializeField] private float attackRadius;
    [SerializeField] private LayerMask whatIsEnemy;

    // knock back condition variable
    private bool isKnocked;
    private Coroutine knockbackCo;
    private Coroutine slowDownCo; // coroutine for slow down effect

    // state related variables
    protected StateMachine stateMachine;
    public int facingDirection { get; private set; } = 1;
    public bool isGrounded { get; private set; } // ground detection flag
    public bool wallDetected { get; private set; }

    public Animator animator { get; private set; } // get the player

    // public Collider2D[] enemyColliders // debug: check for enemy attacks;
    // public Entity_Stats stats { get; private set; } // used to get stats of entity for entity state, now moved to enemy

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        // stats = GetComponent<Entity_Stats>(); // passing stats to entity state 
        // state related initialization
        stateMachine = new StateMachine();
    }

    protected virtual void Start()
    {
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        HandleCollision();
        // HandleInput();
        // HandleMovement();
        // HandleAnimations();
        // HandleFlip();

        // update state machine
        stateMachine.UpdateActiveState();
    }


    // Called by Unity in the editor (and during Play mode if gizmos are enabled)
    // Used to draw debug visuals in the Scene view
    protected virtual void OnDrawGizmos()
    {
        // Draws a straight line in the Scene view
        // The line starts at the GameObject's position (transform.position)
        // and ends at a point groundCheckDistance units below it on the Y axis
        Gizmos.DrawLine(
            groundCheck.position, // Start point of the line
            groundCheck.position + new Vector3(0, -groundCheckDistance) // End point of the line (downward offset)
        );

        Gizmos.DrawWireSphere(attackPoint.position, attackRadius); // measuring the attack range
        Gizmos.DrawLine(primaryWallCheck.position,
            primaryWallCheck.position +
            new Vector3(wallCheckDistance * facingDirection, 0)); // first check measuring distance from wall
        // do secondary wall check if needed
        if (secondaryWallCheck != null)
            Gizmos.DrawLine(secondaryWallCheck.position,
                secondaryWallCheck.position +
                new Vector3(wallCheckDistance * facingDirection, 0)); // second check measuring distance from wall
    }

    public event Action OnFlipped; // event used to set health bar rotation unchanged when enemy flipped


    private void HandleCollision()
    {
        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);
        // do double wall check if required
        if (secondaryWallCheck != null)
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDirection,
                wallCheckDistance,
                whatIsGround) && Physics2D.Raycast(secondaryWallCheck.position, Vector2.right * facingDirection,
                wallCheckDistance,
                whatIsGround);
        else
            // only do one wall check
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDirection,
                wallCheckDistance,
                whatIsGround);
    }

    //[ContextMenu("Flip")]
    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDirection *= -1;
        OnFlipped?.Invoke(); // notify the call back functions registered in the health bar (this help maintain health bar rotation and execute when only necessary)
    }

    public void HandleFlip(float xVelocity)
    {
        if (xVelocity > 0 && !facingRight)
            Flip();
        else if (xVelocity < 0 && facingRight) Flip();
    }

    // used to transfer keyboard input to velocity 
    public void SetVelocity(float xVelocity, float yVelocity)
    {
        if (isKnocked) return; // avoid multiple knockback
        rb.linearVelocity = new Vector2(xVelocity, yVelocity);
        HandleFlip(xVelocity);
    }

    // function calls to switch off attack
    public void CurrentStateAnimationTrigger()
    {
        stateMachine.currentState.AnimationTrigger();
    }

    // callback events for attack
    public void DamageEnemies()
    {
        var enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
        // enemyColliders = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, whatIsEnemy);
        foreach (var enemy in enemyColliders) enemy.GetComponent<Enemy_Old>().TakeDamage();
    }

    // function perform coroutine of knockback
    public void ReceiveKnockback(Vector2 knockback, float duration)
    {
        if (knockbackCo != null)
            StopCoroutine(knockbackCo);
        knockbackCo = StartCoroutine(KnockbackCo(knockback, duration));
    }

    // Coroutine of knockback
    private IEnumerator KnockbackCo(Vector2 knockback, float duration)
    {
        isKnocked = true;
        rb.linearVelocity = knockback;
        yield return new WaitForSeconds(duration);
        rb.linearVelocity = Vector2.zero; // reset velocity to 0 after knockback to avoid sliding 
        isKnocked = false;
    }

    // Entity dead state
    public virtual void EntityDeath()
    {
    }

    // coroutine for slow down attacked target
    // passing canOverrideSlowEffect with default value of false for setting the priority 
    public virtual void SlowDownEntity(float duration, float slowMultiplier, bool canOverrideSlowEffect = false)
    {
        // when there is a conflicting slowdown effect
        if (slowDownCo != null)
        {
            // setup priority  
            if (canOverrideSlowEffect)
                // current one is superior
                StopCoroutine(slowDownCo);
            else
                // previous is superior
                return;
        }

        slowDownCo = StartCoroutine(SlowDownEntityCo(duration, slowMultiplier));
    }

    protected virtual IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        yield return null; // virtual function here just adhering to function return type,  nothing is performed here 
    }

    // method stop slowdown effect
    public virtual void StopSlowDown()
    {
        slowDownCo = null;
    }
}