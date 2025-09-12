public class Player_DashState : PlayerState
{
    private int dashDirection;
    private float originalGravityScale;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_DashState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        skillManager.dash.OnStartEffect(); // upgrade skills if any branch is unlocked 
        player.vfx.DoImageEchoEffect(player.dashDuration); // play shadowing vfx effect 
        // dashDirection = player.facingDirection; // save the direction before entering dash state
        dashDirection =
            player.moveInput.x != 0
                ? (int)player.moveInput.x
                : player.facingDirection; // save the direction before entering dash state
        stateTimer = player.dashDuration; // initial dash time
        originalGravityScale = rb.gravityScale; // store the gravity data before dashing
        rb.gravityScale = 0; // eliminate gravity effect on y velocity while dashing

        player.health.SetCanTakeDamage(false); // can't be damage while in dash mode
    }

    public override void Update()
    {
        base.Update();
        // adjust dash speed
        player.SetVelocity(player.dashSpeed * dashDirection, 0);
        // change to idle state if times out
        if (stateTimer < 0)
        {
            if (player.isGrounded) stateMachine.ChangeState(player.idleState);
            else stateMachine.ChangeState(player.fallState);
        }
    }

    // reset velocity when out of dash mode 
    // preventing out of speed in air dashing
    public override void Exit()
    {
        base.Exit();
        skillManager.dash.OnEndEffect(); // reset upgrade on current skill
        player.SetVelocity(0, 0);
        rb.gravityScale = originalGravityScale; // reset to the gravity before dashing
        player.health.SetCanTakeDamage(true); // back to normal when dash ends
    }

    // if wall is detected while dashing
    // transfer its state
    private void CancelDashIfNeeded()
    {
        if (player.wallDetected)
        {
            if (player.isGrounded)
                stateMachine.ChangeState(player.idleState); // change to idle is on ground
            else
                stateMachine.ChangeState(player.wallSlideState); // change to slide if in air
        }
    }
}