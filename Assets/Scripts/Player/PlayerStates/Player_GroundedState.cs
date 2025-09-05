public class Player_GroundedState : PlayerState
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Player_GroundedState(Player player, StateMachine stateMachine, string stateName) : base(player, stateMachine,
        stateName)
    {
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        // change to fall state only when player is not on the ground and falling
        // not on ground check is necessary since ground detection happens before character actually grounded (velocity on y still negative)
        if (rb.linearVelocity.y < 0 && !player.isGrounded) stateMachine.ChangeState(player.fallState);
        // if Jump is detected from the input system, change to its state
        if (input.Player.Jump.WasPressedThisFrame()) stateMachine.ChangeState(player.jumpState);
        // attack
        if (input.Player.Attack.WasPressedThisFrame()) stateMachine.ChangeState(player.basicAttackState);
        // counter-attack
        if (input.Player.CounterAttack.WasPressedThisFrame()) stateMachine.ChangeState(player.counterAttackState);
        // throw sword, allowed to use if key is pressed and skill is unlocked
        if (input.Player.RangeAttack.WasPressedThisFrame() && skillManager.swordThrow.CanUseSkill())
            stateMachine.ChangeState(player.swordThrowState);
    }
}