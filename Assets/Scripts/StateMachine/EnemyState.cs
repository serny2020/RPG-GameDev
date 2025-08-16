using UnityEngine;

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
    }

    public override void Update()
    {
        base.Update();
        // for testing, trigger attack manually 
        if (Input.GetKeyDown(KeyCode.F))
            stateMachine.ChangeState(enemy.attackState);
        animator.SetFloat("MoveAnimSpeedMultiplier", enemy.MoveAnimSpeedMultiplier); // adjust animation walking speed
    }
}