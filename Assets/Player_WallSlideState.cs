public class Player_WallSlideState : EntityState
{
    public Player_WallSlideState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
    }

    public override void Update()
    {
        base.Update();
        HandleWallSlide();
        // change state if move out of wall
        if (player.wallDetected == false) stateMachine.ChangeState(player.fallState);
        if (player.isGrounded)
        {
            stateMachine.ChangeState(player.idleState);
            player.Flip(); // change facing direction 
        }
    }

    public void HandleWallSlide()
    {
        if (player.moveInput.y < 0)
            player.SetVelocity(player.moveInput.x, rb.linearVelocity.y);
        else
            player.SetVelocity(player.moveInput.x, player.moveInput.y * player.wallSlideSlowMultiplier);
    }
}