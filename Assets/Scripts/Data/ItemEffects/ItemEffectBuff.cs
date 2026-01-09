using System;
using UnityEngine;

// class holds IEnumerator and apply coroutine to each of them 
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Buff effect", fileName = "Item effect data - Buff")]
public class ItemEffectBuff : ItemEffect_DataSO
{
    [SerializeField] private BuffEffectData[] buffsToApply;
    [SerializeField] private float duration;
    [SerializeField] private string source = Guid.NewGuid().ToString();

    private Player_Stats playerStats; // this is replaced by player parameter passed through CanBeUsed

    // public override bool CanBeUsed() // player status now accessed via parameter
    public override bool CanBeUsed(Player player) // player status now accessed via parameter
    {

        if (playerStats == null)
            playerStats = FindFirstObjectByType<Player_Stats>(); // initialize player status to apply buff effect

        // if (playerStats.CanApplyBuffOf(source))
        if (player.stats.CanApplyBuffOf(source))
        {
            this.player = player;
            // same type of buff in inventory can be applied only once
            return true;
        }
        else
        {
            Debug.Log("Same buff effect cannot be applied twice!");
            return false;
        }
    }

    // apply coroutine to array of scriptable objects (coroutine only applied to IEnumerator)
    public override void ExecuteEffect()
    {
        // playerStats.ApplyBuff(buffsToApply, duration, source);
        player.stats.ApplyBuff(buffsToApply, duration, source);
        player = null;
    }
}