using UnityEngine;

public class Enemy_Skeleton : Enemy, ICounterable
{
    protected override void Awake()
    {
        base.Awake();
        // initialize all the enemy states
        idleState = new Enemy_IdleState(this, stateMachine, "idle");
        moveState = new Enemy_MoveState(this, stateMachine, "move");
        attackState = new Enemy_AttackState(this, stateMachine, "attack");
        battleState = new Enemy_BattleState(this, stateMachine, "battle");
        deadState = new Enemy_DeadState(this, stateMachine, "idle");
        stunnedState = new Enemy_StunnedState(this, stateMachine, "stunned");
    }

    protected override void Start()
    {
        base.Start();
        stateMachine.Initialize(idleState); // starts at idle
    }

    // protected override void Update()
    // {
    //     base.Update();
    //     if (Input.GetKeyDown(KeyCode.F)) HandleCounter();
    // }

    public bool CanBeCountered => canBeStunned; // return if current enemy is in counter window

    [ContextMenu("Stun Enemy")]
    public void HandleCounter()
    {
        if (canBeStunned == false) return;
        stateMachine.ChangeState(stunnedState);
    }
}