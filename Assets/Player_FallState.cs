public class Player_FallState : Player_AiredState
{
    public Player_FallState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        if (player.isGrounded) stateMachine.ChangeState(player.idleState);
        if (player.wallDetected) stateMachine.ChangeState(player.wallSlideState);
    }
}