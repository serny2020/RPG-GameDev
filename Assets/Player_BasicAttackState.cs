using UnityEngine;

public class Player_BasicAttackState : EntityState
{
    private const int FirstComboIndex = 1; // attack index starts from 1
    private readonly int comboLimit = 3; // total amount of attacks
    private float attackVelocityTimer; // tracking the time decay of attack 
    private bool comboAttackQueued; // used for seamless connection between combo attack
    private int comboIndex = 1; // for combo attack
    private float lastTimeAttacked; // track time passed from the last attack


    public Player_BasicAttackState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
        // safety check for attack array size
        if (comboLimit != player.attackVelocity.Length)
        {
            Debug.LogWarning("ComboLimit must be size of 3!");
            comboLimit = player.attackVelocity.Length;
        }
    }

    public override void Enter()
    {
        base.Enter();
        comboAttackQueued = false; // initial combo attack status is false
        // check if combo index is out of limit
        ResetComboIndexIfNeeded();
        animator.SetInteger("basicAttackIndex", comboIndex); // set the attack index 
        ApplyAttackVelocity(); // attack feedback initialization
    }

    public override void Update()
    {
        base.Update();
        HandleAttackVelocity(); // disable x velocity while attacking
        if (input.Player.Attack.WasPressedThisFrame())
            // comboAttackQueued = true; // enter combo attack substate
            QueueNextAttack();
        // if event is triggered, enter idle state
        if (triggerCalled)
        {
            if (comboAttackQueued)
            {
                animator.SetBool(animatorStateBoolName, false); // exit current frame of sub-state
                player.EnterAttackStateWithDelay(); // enter next sub-state that is next frame of current attack combo
            }
            else
            {
                stateMachine.ChangeState(player.idleState);
            }
        }
    }

    private void QueueNextAttack()
    {
        if (comboIndex < comboLimit)
            comboAttackQueued = true;
    }

    // avoid sliding while attacking
    private void HandleAttackVelocity()
    {
        attackVelocityTimer -= Time.deltaTime; // sliding within this time is allowed
        if (attackVelocityTimer < 0)
            player.SetVelocity(0, rb.linearVelocity.y);
    }

    // function used to tweak attack behaviour for smooth transfer between move and attack
    private void ApplyAttackVelocity()
    {
        attackVelocityTimer = player.attackVelocityDuration; // sliding duration 
        // adjust attack velocity for different attack
        var attackVelocity = player.attackVelocity[comboIndex - 1]; // get the current attack velocity
        player.SetVelocity(attackVelocity.x * player.facingDirection,
            attackVelocity.y); // give some attack speed
    }

    // play next attack when exit current state
    public override void Exit()
    {
        base.Exit();
        comboIndex++; // play next combo attack
        // start count the time eclipse 
        lastTimeAttacked = Time.time;
    }

    // reset attack index if goes out of limit
    private void ResetComboIndexIfNeeded()
    {
        // if time passed exceed limit, reset combo index
        if (Time.time > lastTimeAttacked + player.comboResetTime) comboIndex = FirstComboIndex;
        // if exceed attack limit, reset combo index
        if (comboIndex > comboLimit) comboIndex = FirstComboIndex;
    }
}