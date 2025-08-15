public class Player_JumpState : Player_AiredState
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
        // NOTE: Avoid transitioning to fall state during a jump attack.
        // The jump attack applies a negative vertical velocity to simulate
        // a heavy downward strike. Without this check, that velocity would
        // incorrectly trigger a fall state transition.
        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState)
            stateMachine.ChangeState(player.fallState);
    }
}