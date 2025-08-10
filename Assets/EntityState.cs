using UnityEngine;

public abstract class EntityState
{
    protected Animator animator;
    protected string animatorStateBoolName;
    protected PlayerInputSet input;
    protected Player player;

    protected Rigidbody2D rb;
    protected StateMachine stateMachine;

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
        animator.SetFloat("yVelocity", rb.linearVelocity.y);
        // if (player.isGrounded) stateMachine.ChangeState(player.idleState);
    }

    public virtual void Exit()
    {
        player.animator.SetBool(animatorStateBoolName, false);
    }
}