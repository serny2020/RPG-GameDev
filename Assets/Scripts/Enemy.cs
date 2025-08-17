using UnityEngine;

public class Enemy : Entity
{
    [Header("Movement details")] public float idleTime = 2;
    public float moveSpeed = 1.4f;
    [Range(0, 2)] public float MoveAnimSpeedMultiplier = 1f; // set animation walking speed

    [Header("Player detection")] [SerializeField]
    private LayerMask whatIsPlayer;

    [SerializeField] private Transform playerCheck;
    [SerializeField] private float playerCheckDistance = 10;

    [Header("Battle details")] public float battleMoveSpeed = 3;

    public float attackDistance = 2;

    // attack timer related variable
    public float battleTimeDuration = 5;
    public float lastTimeWasInBattle;

    public float inGameTime; // debugging checking game time

    // attack hoop
    public float minRetreatDistance = 1;
    public Vector2 retreatVelocity;


    /*
     * define all the enemy states here
     */
    public Enemy_AttackState attackState;
    public Enemy_BattleState battleState; // blender tree comprised move and idle
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;

    protected override void Update()
    {
        base.Update();
        inGameTime = Time.time; // start timer 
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

    // detect if it is player from ray cast function
    public RaycastHit2D PlayerDetected()
    {
        var hit = Physics2D.Raycast(playerCheck.position, Vector2.right * facingDirection, playerCheckDistance,
            whatIsPlayer | whatIsGround);

        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player")) return default;
        return hit;
    }
}