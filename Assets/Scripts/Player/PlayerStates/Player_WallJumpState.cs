public class Player_WallJumpState : PlayerState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_WallJumpState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // jump to the opposite direction of wall
        player.SetVelocity(player.wallJumpForce.x * -player.facingDirection, player.wallJumpForce.y);
    }

    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.y < 0) stateMachine.ChangeState(player.fallState); // change to fall state if in air
        if (player.wallDetected)
            stateMachine.ChangeState(player.wallSlideState); // back to slide state if attach to wall again
    }
}