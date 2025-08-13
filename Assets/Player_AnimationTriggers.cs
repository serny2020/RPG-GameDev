using UnityEngine;

public class Player_AnimationTriggers : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = GetComponentInParent<Player>();
    }

    // turn on attack
    public void CurrentStateTrigger()
    {
        player.CallAnimationTrigger();
    }
}