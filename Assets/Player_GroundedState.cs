public class Player_GroundedState : EntityState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_GroundedState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    // Update is called once per frame
    public override void Update()
    {
        // if (player.input.Player)
        if (input.Player.Jump.WasPerformedThisFrame()) stateMachine.ChangeState(player.jumpState);
    }
}