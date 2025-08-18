using UnityEngine;

public class Enemy_DeadState : EnemyState
{
    private readonly Collider2D col;

    public Enemy_DeadState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
        col = enemy.GetComponent<Collider2D>(); // used to disable collider to fall off screen
    }

    public override void Enter()
    {
        animator.enabled = false; // froze on last frame when dead
        col.enabled = false;

        rb.gravityScale = 12; // increase gravity
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 15);
        stateMachine.SwitchOffStateMachine();
    }
}