public class Enemy_AttackState : EnemyState
{
    public Enemy_AttackState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        SyncAttackSpeed(); // change attack speed with attackSpeedMultiplier (in unity animator parameter settings)
    }

    public override void Update()
    {
        base.Update();
        if (triggerCalled)
            stateMachine.ChangeState(enemy
                .battleState); // tracing the player in the battle state even after current attack state finished
    }
}