public class Player_JumpState : EntityState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // velocity on x remains, set velocity on y
        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();
        if (rb.linearVelocity.y < 0) stateMachine.ChangeState(player.fallState);
    }
}