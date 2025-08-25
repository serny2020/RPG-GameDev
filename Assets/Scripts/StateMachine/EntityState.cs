using UnityEngine;

public abstract class EntityState
{
    protected Animator animator;
    protected string animatorStateBoolName;
    protected Rigidbody2D rb;
    protected float stateDuration;
    protected StateMachine stateMachine;
    protected float stateTimer; // clock counting the dash time
    protected Entity_Stats stats; // entity stats related properties, passing to all the child entity
    protected bool triggerCalled; // toggle off attack

    public EntityState(StateMachine stateMachine, string animatorStateBoolName)
    {
        this.stateMachine = stateMachine;
        this.animatorStateBoolName = animatorStateBoolName;
    }

    public virtual void Enter()
    {
        animator.SetBool(animatorStateBoolName, true);
        triggerCalled = false; // default state of attack
    }

    public virtual void Update()
    {
        stateTimer -= Time.deltaTime; // dash time counting down
        UpdateAnimationParameters(); // update the animation speed 
    }

    public virtual void Exit()
    {
        animator.SetBool(animatorStateBoolName, false); // exit state by setting state bool var to false
    }

    // event turn off attack
    public void AnimationTrigger()
    {
        triggerCalled = true;
    }

    public virtual void UpdateAnimationParameters()
    {
    }

    // for all entities to change attack speed, passed from entity stats class (properties center control)
    // value from unity animator parameters 
    public void SyncAttackSpeed()
    {
        var attackSpeed = stats.offense.attackSpeed.GetValue();
        animator.SetFloat("attackSpeedMultiplier", attackSpeed);
    }
}