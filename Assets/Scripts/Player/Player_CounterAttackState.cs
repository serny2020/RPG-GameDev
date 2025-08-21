public class Player_CounterAttackState : PlayerState
{
    private readonly Player_Combat combat;
    private bool counteredSomebody;

    public Player_CounterAttackState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
        combat = player.GetComponent<Player_Combat>();
    }

    public override void Enter()
    {
        base.Enter();
        stateTimer =
            combat.GetCounterRecoveryDuration(); // counterattack cooldown time, prevent sequential counterattack of unattackable shield 
        counteredSomebody = combat.CounterAttackPerformed(); // counter attack on list of enemies if necessary
        animator.SetBool("counterAttackPerformed", counteredSomebody); // play animation in counterattack state
        // stateTimer = 1;
    }

    public override void Update()
    {
        base.Update();
        // if (stateTimer < 0) stateMachine.ChangeState(player.idleState);
        player.SetVelocity(0, rb.linearVelocity.y); // avoid sliding while in conunter attack mode
        if (triggerCalled)
            stateMachine.ChangeState(player
                .idleState); // change to idle state automatically when counterattack animation event ends

        if (stateTimer < 0 && counteredSomebody == false)
            // if no counterattack is performed and cooldown time of counterattack is over, reset to idle state
            stateMachine.ChangeState(player.idleState);
    }
}