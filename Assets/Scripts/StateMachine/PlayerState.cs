// class that holding information about player state

public abstract class PlayerState : EntityState
{
    protected PlayerInputSet input;
    protected Player player;
    protected Player_SkillManager skillManager;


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
        skillManager = player.skillManager;
    }

    public override void Update()
    {
        base.Update();
        // if (player.isGrounded) stateMachine.ChangeState(player.idleState);
        // enter dash state if keyboard is detected 
        if (input.Player.Dash.WasPressedThisFrame() && CanDash())
        {
            skillManager.dash.SetSkillOnCooldown();
            stateMachine.ChangeState(player.dashState);
        }

        // player allowed transit to domain expansion state from any state
        if (input.Player.UltimateSpell.WasPressedThisFrame() && skillManager.domainExpansion.CanUseSkill())
        {
            if (skillManager.domainExpansion.InstantDomain())
                // do domain_slowing down, create domain at where the player is
                skillManager.domainExpansion.CreateDomain();
            else
                // do the other two domain expansion upgrade, jump then expansion
                stateMachine.ChangeState(player.domainExpansionState);

            skillManager.domainExpansion.SetSkillOnCooldown(); // cool down for domain expansion
        }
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
        if (skillManager.dash.CanUseSkill() == false) return false; // skill setting from centralized manager 
        if (player.wallDetected) return false;
        // avoid dash while in domain expansion 
        if (stateMachine.currentState == player.dashState ||
            stateMachine.currentState == player.domainExpansionState) return false;
        return true;
    }
}