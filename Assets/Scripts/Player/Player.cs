using System;
using System.Collections;
using UnityEngine;

public class Player : Entity
{
    public UI ui { get; private set; } // get the ui for skill tree
    public Player_SkillManager skillManager { get; private set; } // component manage all skills 
    public Player_VFX vfx { get; private set; } // vfx used displaying shadows 
    public Entity_Health health { get; private set; }
    public Entity_StatusHandler statusHandler { get; private set; }
    public Vector2 mousePosition { get; private set; } // detect mouse position for flipping sword throw 
    public Player_Combat combat { get; private set; } // get player combat properties 
    public Inventory_Player inventory { get; private set; } // to invoke item quick access 
    public Player_Stats stats { get; private set; } // entity now doesn't have status, so player needs its own status

    # region oldInput

    private float xInput; // for old input system

    // movement and attack event related variable
    private bool canJump = true;

    private bool canMove = true;

    # endregion

    [Header("Movement details")] [SerializeField]
    public float moveSpeed = 8f;

    public float jumpForce = 12f;
    [Range(0, 1)] public float wallSlideSlowMultiplier = 0.7f;
    [Range(0, 1)] public float inAirMultiplier = 0.7f; // reduce horizontal speed in air

    public Vector2 wallJumpForce; // force when performing wall jump

    // variables for dashing
    [Space] public float dashDuration = 0.25f;
    public float dashSpeed = 20;


    [Header("Attack details")]
    // variable used to tweak smooth attack transition from other states
    public Vector2[] attackVelocity;

    public Vector2 jumpAttackVelocity;
    public float attackVelocityDuration = .1f;

    public float comboResetTime = 1; // variable to track the time of combo attack

    private Coroutine queuedAttackCo; // used for smooth transition within attack combo

    [Header("Ultimate ability details")] public float riseSpeed = 25;
    public float riseMaxDistance = 3;

    protected override void Awake()
    {
        base.Awake();

        ui = FindAnyObjectByType<UI>(); // get ui component, this is costly operation, never call it in Update()
        input = new PlayerInputSet(); // new input system 
        ui.SetupControlsUI(input); // for keyboard control on ui

        skillManager = GetComponent<Player_SkillManager>(); // get the script 
        vfx = GetComponent<Player_VFX>(); // vfx used in child class (Player_DashState)
        statusHandler = GetComponent<Entity_StatusHandler>();
        health = GetComponent<Entity_Health>();
        combat = GetComponent<Player_Combat>();
        inventory = GetComponent<Inventory_Player>();

        stats = GetComponent<Player_Stats>(); // init player status

        idleState = new Player_IdleState(this, stateMachine, "idle");
        moveState = new Player_MoveState(this, stateMachine, "move");
        jumpState = new Player_JumpState(this, stateMachine, "jumpFall");
        fallState = new Player_FallState(this, stateMachine, "jumpFall");
        wallSlideState = new Player_WallSlideState(this, stateMachine, "wallSlide");
        wallJumpState = new Player_WallJumpState(this, stateMachine, "jumpFall");
        dashState = new Player_DashState(this, stateMachine, "dash");
        basicAttackState = new Player_BasicAttackState(this, stateMachine, "basicAttack");
        jumpAttackState = new Player_JumpAttackState(this, stateMachine, "jumpAttack");
        deadState = new Player_DeadState(this, stateMachine, "dead");
        counterAttackState = new Player_CounterAttackState(this, stateMachine, "counterAttack");
        swordThrowState = new Player_SwordThrowState(this, stateMachine, "swordThrow");
        domainExpansionState = new Player_DomainExpansionState(this, stateMachine, "jumpFall");
    }

    // initialize state machine 
    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState);
    }

    // enable new input system
    private void OnEnable()
    {
        input.Enable();

        // register new input system to the game engine
        input.Player.Movement.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        input.Player.Movement.canceled += ctx => moveInput = Vector2.zero;
        // keys for doing shard skill
        // TryUseSkill switch different shard upgrade
        input.Player.Spell.performed += ctx => skillManager.shard.TryUseSkill();
        // detecting mouse position (2d vector on screen) 
        input.Player.Mouse.performed += ctx => mousePosition = ctx.ReadValue<Vector2>();
        // invoke time echo of creating shadow of player
        input.Player.Spell.performed += ctx => skillManager.timeEcho.TryUseSkill();
        // toggle merchant ui
        input.Player.Interact.performed += ctx => TryInteract();
        // item quick access with shortcut
        input.Player.QuickItemSlot_1.performed +=
            ctx => inventory.TryUseQuickItemInSlot(1); // consume item in shortcut slot 1
        input.Player.QuickItemSlot_2.performed +=
            ctx => inventory.TryUseQuickItemInSlot(2); // consume item in shortcut slot 2

        // // keys for toggle skill tree ui
        // input.Player.ToggleSkillTreeUI.performed += ctx => ui.ToggleSkillTreeUI();
        // // toggle inventory ui
        // input.Player.ToggleInventoryUI.performed += ctx => ui.ToggleInventoryUI();
    }

    private void OnDisable()
    {
        input.Disable();
    }

    public static event Action
        OnPlayerDeath; // used to change all enemy state to idle, global variable used without instantiation 

    // method to teleport player
    public void TeleportPlayer(Vector3 position)
    {
        transform.position = position;
    }

    // method find the closed merchant and toggle ui
    private void TryInteract()
    {
        Transform closest = null;
        var closestDistance = Mathf.Infinity;

        // collect all merchants within the range
        var objectsAround = Physics2D.OverlapCircleAll(transform.position, 1f);

        // find the closest interactive object to player 
        foreach (var target in objectsAround)
        {
            var interactable = target.GetComponent<IInteractable>();
            if (interactable == null) continue;

            var distance = Vector2.Distance(transform.position, target.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = target.transform;
            }
        }

        if (closest == null)
            return;

        closest.GetComponent<IInteractable>().Interact(); // interact with the closest object 
    }


    // code handling combo attacks
    public void EnterAttackStateWithDelay()
    {
        if (queuedAttackCo != null) StopCoroutine(queuedAttackCo); // prevent multiple substate triggered at once 

        queuedAttackCo = StartCoroutine(EnterAttackStateWithDelayCo());
    }

    private IEnumerator EnterAttackStateWithDelayCo()
    {
        yield return new WaitForEndOfFrame(); // wait until current combo attack finished
        stateMachine.ChangeState(basicAttackState); // stay in combo attack state but enter the next combo attack frame 
    }

    // method changing to dead state
    public override void EntityDeath()
    {
        base.EntityDeath();
        OnPlayerDeath?.Invoke(); // notify all the enemies 
        stateMachine.ChangeState(deadState);
    }

    // implementation of slowdown effect
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        var originalMoveSpeed = moveSpeed;
        var originalJumpForce = jumpForce;
        var originalAnimSpeed = animator.speed;
        var originalWallJump = wallJumpForce;
        var originalJumpAttack = jumpAttackVelocity;
        var originalAttackVelocity = attackVelocity;

        var speedMultiplier = 1 - slowMultiplier;

        moveSpeed = moveSpeed * speedMultiplier;
        jumpForce = jumpForce * speedMultiplier;
        animator.speed = animator.speed * speedMultiplier;
        wallJumpForce = wallJumpForce * speedMultiplier;
        jumpAttackVelocity = jumpAttackVelocity * speedMultiplier;

        for (var i = 0; i < attackVelocity.Length; i++) attackVelocity[i] = attackVelocity[i] * speedMultiplier;

        yield return new WaitForSeconds(duration);

        moveSpeed = originalMoveSpeed;
        jumpForce = originalJumpForce;
        animator.speed = originalAnimSpeed;
        wallJumpForce = originalWallJump;
        jumpAttackVelocity = originalJumpAttack;

        for (var i = 0; i < attackVelocity.Length; i++) attackVelocity[i] = originalAttackVelocity[i];
    }

    /*
     * below is code for old input system
     */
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

    // callback events for move and attack
    public void EnableMovementAndJump(bool enable)
    {
        canMove = enable;
        canJump = enable;
    }


    #region New input system

    public PlayerInputSet input { get; private set; } // get new input system

    public Vector2 moveInput { get; private set; } // for registering new input from input

    #endregion

    #region State machine related variables

    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_FallState fallState { get; private set; }
    public Player_WallSlideState wallSlideState { get; private set; }
    public Player_WallJumpState wallJumpState { get; private set; } // wall jump direction
    public Player_DashState dashState { get; private set; } // dash state
    public Player_BasicAttackState basicAttackState { get; private set; } // basic attack state 
    public Player_JumpAttackState jumpAttackState { get; private set; } // jump attack

    public Player_DeadState deadState { get; private set; } // player dead

    public Player_CounterAttackState counterAttackState { get; private set; } // player counter attack state
    public Player_SwordThrowState swordThrowState { get; private set; } // player throwing sword 

    public Player_DomainExpansionState domainExpansionState { get; private set; }

    #endregion

    /*
     * End of old input system
     */
}