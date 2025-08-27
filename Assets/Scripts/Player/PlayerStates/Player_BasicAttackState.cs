using UnityEngine;

public class Player_BasicAttackState : PlayerState
{
    private const int FirstComboIndex = 1; // attack index starts from 1
    private readonly int comboLimit = 3; // total amount of attacks
    private int attackDir; // attack direction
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
        // change attack speed by attackSpeedMultiplier
        SyncAttackSpeed();

        // change attack direction if necessary
        if (player.moveInput.x != 0)
            attackDir = (int)player.moveInput.x;
        else
            attackDir = player.facingDirection;
        animator.SetInteger("basicAttackIndex", comboIndex); // set the attack index for attack combo
        ApplyAttackVelocity(); // attack feedback initialization
    }

    public override void Update()
    {
        base.Update();
        HandleAttackVelocity(); // disable x velocity while attacking
        if (input.Player.Attack.WasPressedThisFrame())
            // comboAttackQueued = true; // enter combo attack substate
            QueueNextAttack();
        // if event is triggered, exit state
        if (triggerCalled) HandleStateExit();
    }

    private void HandleStateExit()
    {
        if (comboAttackQueued)
        {
            animator.SetBool(animatorStateBoolName,
                false); // exit current frame of sub-state, this doesn't change current state, still in combo attack state so no Enter method is called and comboAttackQueued stay true
            // enterAttackStateWithDelay use coroutine to wait until previous sub-state combo frame finished before executing next frame
            player.EnterAttackStateWithDelay(); // stay in the same state but play next frame by waiting previous frame finish
        }
        else
        {
            stateMachine.ChangeState(player.idleState);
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
        // player.SetVelocity(attackVelocity.x * player.facingDirection,
        player.SetVelocity(attackVelocity.x * attackDir,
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