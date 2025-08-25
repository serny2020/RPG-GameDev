// class that holding information about player state

public abstract class PlayerState : EntityState
{
    protected PlayerInputSet input;
    protected Player player;


    /*
     * Class constructor for player state
     * Player is the current object
     * stateMachine is the root of all state classes
     * stateName is the switch value used to toggle on/off the state
     */
    public PlayerState(Player player, StateMachine stateMachine, string stateName) : base(stateMachine, stateName)
    {
        this.player = player;
        rb = player.rb;
        animator = player.animator;
        input = player.input;
        stats = player.stats;
    }

    public override void Update()
    {
        base.Update();
        // if (player.isGrounded) stateMachine.ChangeState(player.idleState);
        // enter dash state if keyboard is detected 
        if (input.Player.Dash.WasPressedThisFrame() && CanDash()) stateMachine.ChangeState(player.dashState);
    }

    public override void UpdateAnimationParameters()
    {
        base.UpdateAnimationParameters();
        animator.SetFloat("yVelocity",
            rb.linearVelocity
                .y); // change to jump state if velocity in v detected (The state transition is handled by unity here)
    }

    // more constraints for transferring to dash state
    // dash while in dash is not allowed
    // dash while in slide is not allowed
    private bool CanDash()
    {
        if (player.wallDetected) return false;
        if (stateMachine.currentState == player.dashState) return false;
        return true;
    }
}