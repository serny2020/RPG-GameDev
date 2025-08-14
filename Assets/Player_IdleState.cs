public class Player_IdleState : Player_GroundedState
{
    public Player_IdleState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        // to avoid sliding, reset velocity to 0 when entering idle state
        player.SetVelocity(0, rb.linearVelocity.y);
    }

    public override void Update()
    {
        base.Update();

        // prevent moving into wall
        if (player.moveInput.x == player.facingDirection && player.wallDetected)
            return; // skip the code below

        if (player.moveInput.x != 0)
            stateMachine.ChangeState(player.moveState);

        // if (player.input.Player.Jump.WasPressedThisFrame()) Debug.Log("Jump");
    }
}