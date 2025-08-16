public class Enemy_GroundedState : EnemyState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Enemy_GroundedState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Update()
    {
        base.Update();

        if (enemy.PlayerDetection() == true)
            // change to battle state if player is detected 
            stateMachine.ChangeState(enemy.battleState);
    }
}