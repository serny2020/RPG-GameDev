using UnityEngine;

public class PlayerAnimationEvents_Old : MonoBehaviour
{
    // for debugging purpose
    // private void AttackStarted()
    // {
    //     Debug.Log("Attack started");
    // }

    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>(); // get parent component 
    }

    // play damage from attack
    public void DamageEnemies()
    {
        player.DamageEnemies();
    }

    private void DisableMovementAndJump()
    {
        player.EnableMovementAndJump(false);
    }

    private void EnableMovementAndJump()
    {
        player.EnableMovementAndJump(true);
    }
}