using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    private Transform player; // to get the player location by ray cast 

    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        // get the player location 
        if (player == null)
            // player = GameObject.Find("Player").transform // costly operation
            player = enemy.PlayerDetection().transform; // use ray cast to get player
    }

    public override void Update()
    {
        base.Update();
        // set the time of meeting player last time
        if (enemy.PlayerDetection() == true) UpdateBattleTimer();
        if (BattleTimeIsOver())
            // change to idle after forget time
            stateMachine.ChangeState(enemy.idleState);
        // perform action of battle state 
        if (WithinAttackRange())
            // attack if within range
            stateMachine.ChangeState(enemy.attackState);
        else
            // move towards player in the x direction
            enemy.SetVelocity(enemy.battleMoveSpeed * DirectionToPlayer(), rb.linearVelocity.y);
    }
    
    // set forget time when player disappear from range
    private bool BattleTimeIsOver() => Time.time > enemy.lastTimeWasInBattle + enemy.battleTimeDuration;

    private void UpdateBattleTimer()
    {
        enemy.lastTimeWasInBattle = Time.time;
    }

    private bool WithinAttackRange()
    {
        return DistanceToPlayer() < enemy.attackDistance;
        // return true if player is with attack range
    }

    // return the distance to the player
    private float DistanceToPlayer()
    {
        if (player == null) return float.MaxValue;
        return Mathf.Abs(player.position.x - enemy.transform.position.x);
    }

    // check the direction of player
    private int DirectionToPlayer()
    {
        if (player == null) return 0;
        return player.position.x > enemy.transform.position.x ? 1 : -1;
    }
}