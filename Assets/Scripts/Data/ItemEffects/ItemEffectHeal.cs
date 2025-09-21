using UnityEngine;

// class define the behavior of restoring player's health
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Heal effect", fileName = "Item effect data - Heal")]
public class ItemEffectHeal : ItemEffect_DataSO
{
    [SerializeField] private float healPercent = .1f; // percentage restore for health

    public override void ExecuteEffect()
    {
        var player = FindFirstObjectByType<Player>(); // connect to player's stat

        var healAmount = player.stats.GetMaxHealth() * healPercent; // calculate health restore amount 

        player.health.IncreaseHealth(healAmount); // restore health
    }
}