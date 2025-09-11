public class Enemy_MoveState : Enemy_GroundedState
{
    public Enemy_MoveState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        // flip after pause for seconds from idle state
        if (enemy.isGrounded == false || enemy.wallDetected) enemy.Flip();
    }

    public override void Update()
    {
        base.Update();
        // GetMoveSpeed considered slowdown effect
        enemy.SetVelocity(enemy.GetMoveSpeed() * enemy.facingDirection, rb.linearVelocity.y); // enemy moving
        if (enemy.isGrounded == false || enemy.wallDetected)
            // flip if on the edge of ground 
            stateMachine.ChangeState(enemy.idleState); // pause for second
    }
}