public class EnemyState : EntityState
{
    // specific class representing state of enemy
    protected Enemy enemy; // get enemy properties 

    public EnemyState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(stateMachine,
        animatorStateBoolName)
    {
        // get access to the enemy object and associated member status 
        this.enemy = enemy;
        rb = enemy.rb;
        animator = enemy.animator;
        stats = enemy.stats; // get entity stats properties 
    }

    public override void Update()
    {
        base.Update();
        // for testing, trigger attack manually 
        // if (Input.GetKeyDown(KeyCode.F))
        //     stateMachine.ChangeState(enemy.attackState);
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        // adjust walking animation speed by setting the battle multiplier
        var battleAnimSpeedMultiplier =
            enemy.battleMoveSpeed / enemy.moveSpeed; // multiplier is the division difference
        animator.SetFloat("battleAnimSpeedMultiplier", battleAnimSpeedMultiplier);
        animator.SetFloat("moveAnimSpeedMultiplier", enemy.MoveAnimSpeedMultiplier); // adjust animation walking speed
        animator.SetFloat("xVelocity", rb.linearVelocity.x); // toggle move or idle in the battle state
    }
}