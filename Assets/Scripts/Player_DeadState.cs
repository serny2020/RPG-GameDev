public class Player_DeadState : PlayerState
{
    public Player_DeadState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    // disable player input when player is dead
    public override void Enter()
    {
        base.Enter();
        input.Disable();
        rb.simulated = false; // disable player detection (ray cast from physic simulation) 
    }
}