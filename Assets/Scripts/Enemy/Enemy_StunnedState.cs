using UnityEngine;

public class Enemy_StunnedState : EnemyState
{
    private readonly Enemy_VFX vfx; // ends of invincible state when in stunned state

    public Enemy_StunnedState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
        vfx = enemy.GetComponentInParent<Enemy_VFX>();
    }

    public override void Enter()
    {
        base.Enter();
        // disable indicator for invincible attack state of enemy
        vfx.EnableAttackAlert(false);
        enemy.EnableCounterWindow(false);

        stateTimer = enemy.stunnedDuration;
        rb.linearVelocity =
            new Vector2(enemy.stunnedVelocity.x * -enemy.facingDirection,
                rb.linearVelocity.y); // jump back when in stunned
    }

    public override void Update()
    {
        base.Update();
        if (stateTimer <= 0) stateMachine.ChangeState(enemy.idleState);
    }
}