public class Player_AiredState : EntityState
{
    public Player_AiredState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Update()
    {
        base.Update();
        if (player.moveInput.x != 0)
            player.SetVelocity(player.moveInput.x * (player.moveSpeed * player.inAirMultiplier), rb.linearVelocity.y);
        // change to jump attack state if attack is pressed
        if (input.Player.Attack.WasPressedThisFrame()) stateMachine.ChangeState(player.jumpAttackState);
    }
}