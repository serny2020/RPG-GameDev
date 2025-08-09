using UnityEngine;

public abstract class EntityState
{
    protected Animator animator;
    protected string animatorStateBoolName;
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
    }

    public virtual void Enter()
    {
        player.animator.SetBool(animatorStateBoolName, true);
    }

    public virtual void Update()
    {
        Debug.Log("I run update of " + animatorStateBoolName);
    }

    public virtual void Exit()
    {
        player.animator.SetBool(animatorStateBoolName, false);
    }
}