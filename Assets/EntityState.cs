using UnityEngine;

public abstract class EntityState
{
    protected Animator animator;
    protected string animatorStateBoolName;
    protected PlayerInputSet input;
    protected Player player;

    protected Rigidbody2D rb;
    protected StateMachine stateMachine;
    protected float stateTimer; // clock counting the dash time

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
        player.animator.SetBool(animatorStateBoolName, false);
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