using System.Collections;
using UnityEngine;

public class Enemy : Entity
{
    public Entity_Stats stats { get; private set; } // used to get stats of entity for entity state, from entity object
    public Enemy_Health health {get; private set;}
    [Header("Movement details")] public float idleTime = 2;
    public float moveSpeed = 1.4f; // idle speed
    [Range(0, 2)] public float MoveAnimSpeedMultiplier = 1f; // set animation walking speed

    [Header("Player detection")] [SerializeField]
    private LayerMask whatIsPlayer;

    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 10;

    [Header("Battle details")] public float battleMoveSpeed = 3; // speed in battle move (discover player)

    public float attackDistance = 2;

    // attack timer related variable
    public float battleTimeDuration = 5;
    public float lastTimeWasInBattle;

    public float inGameTime; // debugging checking game time

    // attack hoop
    public float minRetreatDistance = 1;
    public Vector2 retreatVelocity;

    [Header("Stunned state details")] public float stunnedDuration = 1;
    public Vector2 stunnedVelocity = new(7, 7);
    [SerializeField] protected bool canBeStunned;


    #region enemy speed controller

    // refactor slowdown multiplier here
    // when enemy in domain, it glitched, since activeSlowMultiplier and slowMultiplier is different
    public float activeSlowMultiplier { get; private set; } = 1;

    // method return the speed considering slowing effects 
    // moveSpeed encapsulated in this method 
    // so use of moveSpeed don't need to worry about slowdown effect
    public float GetMoveSpeed()
    {
        return moveSpeed * activeSlowMultiplier;
    }

    public float GetBattleMoveSpeed()
    {
        return battleMoveSpeed * activeSlowMultiplier;
    }

    #endregion

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<Enemy_Health>(); // get enemy health used for domain expansion list to exclude dead one
        stats = GetComponent<Entity_Stats>(); // passing stats to entity state, from entity
    }

    // slowdown vfx effect
    // improved method on the slow logic below, slowdown multiplier only control current animation speed 
    // moveSpeed and BattleMoveSpeed is handled in separate method
    // Here might be the reason of enemy glitching when entering the domain, slowMultiplier value is conflicted
    protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        activeSlowMultiplier = 1 - slowMultiplier;

        animator.speed = animator.speed * activeSlowMultiplier; // reduce moving speed

        yield return new WaitForSeconds(duration);
    }

    // implementation of slowdown effect
    // protected override IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    // {
    //     // 1. Store original speeds
    //     var originalMoveSpeed = moveSpeed;
    //     var originalBattleSpeed = battleMoveSpeed;
    //     var originalAnimSpeed = animator.speed;
    //
    //     // 2. Calculate how much to slow down
    //     var speedMultiplier = 1 - slowMultiplier;
    //
    //     // 3. Apply the slowdown
    //     moveSpeed = moveSpeed * speedMultiplier;
    //     battleMoveSpeed = battleMoveSpeed * speedMultiplier;
    //     animator.speed = animator.speed * speedMultiplier;
    //
    //     // 4. Wait for the effect duration
    //     yield return new WaitForSeconds(duration);
    //
    //     // 5. Restore original values
    //     moveSpeed = originalMoveSpeed;
    //     battleMoveSpeed = originalBattleSpeed;
    //     animator.speed = originalAnimSpeed;
    // }

    public override void StopSlowDown()
    {
        // reset speed
        activeSlowMultiplier = 1;
        animator.speed = 1;
        base.StopSlowDown(); // stop slow down when enemy outside of domain
    }

    /*
     * define all the enemy states here
     */
    public Enemy_AttackState attackState;
    public Enemy_BattleState battleState; // blender tree comprised move and idle
    public Enemy_DeadState deadState;
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;
    public Enemy_StunnedState stunnedState;
    public Transform player { get; private set; } // get the player object from TryEnterBattleState method 

    protected override void Update()
    {
        base.Update();
        inGameTime = Time.time; // start timer 
    }

    // register all the events
    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
    }

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        // measure distance to player
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position,
            new Vector3(playerCheck.position.x + facingDirection * playerCheckDistance, playerCheck.position.y,
                playerCheck.position.y));
        // measure attack distance
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(playerCheck.position,
            new Vector3(playerCheck.position.x + facingDirection * attackDistance, playerCheck.position.y,
                playerCheck.position.y));
        // measure attack hoop
        Gizmos.color = Color.green;
        Gizmos.DrawLine(playerCheck.position,
            new Vector3(playerCheck.position.x + facingDirection * minRetreatDistance, playerCheck.position.y,
                playerCheck.position.y));
    }

    public void TryEnterBattleState(Transform player)
    {
        // make sure not in the battle state nor attack state
        if (stateMachine.currentState == battleState)
            return;
        if (stateMachine.currentState == attackState)
            return;
        this.player = player; // passing the player object 
        stateMachine.ChangeState(battleState);
    }

    // detect if it is player from ray cast function
    public RaycastHit2D PlayerDetected()
    {
        var hit = Physics2D.Raycast(playerCheck.position, Vector2.right * facingDirection, playerCheckDistance,
            whatIsPlayer | whatIsGround);

        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player")) return default;
        return hit;
    }

    // player reference either from direction of ray cast or from behind 
    public Transform GetPlayerReference()
    {
        if (player == null) player = PlayerDetected().transform;
        return player;
    }

    // enemy dead
    public override void EntityDeath()
    {
        base.EntityDeath();
        stateMachine.ChangeState(deadState);
    }

    // call back function changing state when player dead
    private void HandlePlayerDeath()
    {
        stateMachine.ChangeState(idleState);
    }

    // toggle method for stunned state
    public void EnableCounterWindow(bool enable)
    {
        canBeStunned = enable;
    }
}