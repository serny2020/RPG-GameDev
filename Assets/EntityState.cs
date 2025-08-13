using UnityEngine;

// class that holding information about player state
public abstract class EntityState
{
    protected Animator animator;
    protected string animatorStateBoolName;
    protected PlayerInputSet input;
    protected Player player;

    protected Rigidbody2D rb;
    protected float stateDuration;
    protected StateMachine stateMachine;
    protected float stateTimer; // clock counting the dash time
    protected bool triggerCalled; // toggle off attack

    /*
     * Class constructor for entity state
     * Player is the current object
     * stateMachine is the root of all state classes
     * stateName is the switch value used to toggle on/off the state
     */
    public EntityState(Player player, StateMachine stateMachine, string stateName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        animatorStateBoolName = stateName;

        rb = player.rb;
        animator = player.animator;
        input = player.input;
    }

    public virtual void Enter()
    {
        player.animator.SetBool(animatorStateBoolName, true);
        triggerCalled = false; // default state of attack
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime; // dash time counting down
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
        // if (player.isGrounded) stateMachine.ChangeState(player.idleState);
        // enter dash state if keyboard is detected 
        if (input.Player.Dash.WasPressedThisFrame() && CanDash()) stateMachine.ChangeState(player.dashState);
    }

    public virtual void Exit()
    {
        player.animator.SetBool(animatorStateBoolName, false); // exit state by setting state bool var to false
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

    // event turn off attack
    public void CallAnimationTrigger()
    {
        triggerCalled = true;
    }
}