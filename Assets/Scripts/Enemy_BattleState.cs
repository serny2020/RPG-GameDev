using UnityEngine;

public class Enemy_BattleState : EnemyState
{
    public Enemy_BattleState(Enemy enemy, StateMachine stateMachine, string animatorStateBoolName) : base(enemy,
        stateMachine, animatorStateBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        Debug.Log("I enter battle state");
    }
}