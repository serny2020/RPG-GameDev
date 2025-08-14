public class Player_JumpAttackState : EntityState
{
    private bool touchedGround; // used to check if it is the first time touch the ground

    public Player_JumpAttackState(Player player, StateMachine stateMachine, string stateName) : base(player,
        stateMachine, stateName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        touchedGround = false; // initial false since jump attack is in the air

        // adjust jump attack velocity
        player.SetVelocity(player.jumpAttackVelocity.x * player.facingDirection, player.jumpAttackVelocity.y);
    }

    public override void Update()
    {
        base.Update();
        if (player.isGrounded && touchedGround == false)
        {
            // begin attack if on ground
            touchedGround = true; // on the ground 
            animator.SetTrigger("jumpAttackTrigger");
            player.SetVelocity(0, rb.linearVelocity.y); // set x velocity to 0
        }

        // change to idle if event trigger is detected and on ground 
        if (triggerCalled && player.isGrounded) stateMachine.ChangeState(player.idleState);
    }
}