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
    public Enemy_AttackState attackState;

    public Enemy_BattleState battleState;

    // define all the enemy states here
    public Enemy_IdleState idleState;
    public Enemy_MoveState moveState;

    // measure distance to player
    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(playerCheck.position,
            new Vector3(playerCheck.position.x + facingDirection * playerCheckDistance, playerCheck.position.y,
                playerCheck.position.y));
    }

    // detect if it is player
    public RaycastHit2D PlayerDetection()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, Vector2.right * facingDirection, playerCheckDistance,
            whatIsPlayer | whatIsGround);
        
        if (hit.collider == null || hit.collider.gameObject.layer != LayerMask.NameToLayer("Player")) return default;
        return hit;
    }
}