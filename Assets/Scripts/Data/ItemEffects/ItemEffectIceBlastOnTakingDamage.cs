using UnityEngine;

[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Ice blast",
    fileName = "Item effect data - Ice blast on taking damage")]
public class ItemEffectIceBlastOnTakingDamage : ItemEffect_DataSO
{
    [SerializeField] private ElementalEffectData effectData; // elemental damage effect values from unity ui (serializable object) 
    [SerializeField] private float iceDamage;
    [SerializeField] private LayerMask whatIsEnemy;

    [Space] [SerializeField] private float healthPercentTrigger = .25f; // threshold triggering ice blast 
    [SerializeField] private float cooldown;
    private float lastTimeUsed = -999; // for cooldown

    [Header("Vfx Objects")] [SerializeField]
    private GameObject iceBlastVfx;

    [SerializeField] private GameObject onHitVfx;

    // method of creating ice blast when health of player below certain amount 
    public override void ExecuteEffect()
    {
        // Debug.Log("Ice blast on taking damage");
        var noCooldown = Time.time >= lastTimeUsed + cooldown; // cooldown time 
        var reachedThreshold =
            player.health.GetHealthPercent() <=
            healthPercentTrigger; // trigger blast threshold, get player health from ItemEffect_DataSO reference

        if (noCooldown && reachedThreshold)
        {
            // vfx is played in player object, since current class is scriptable which can't play vfx
            player.vfx.CreateEffectOf(iceBlastVfx, player.transform); // blast vfx
            lastTimeUsed = Time.time;
            DamageEnemiesWithIce(); // do damage to all enemies within the range and play hit vfx
        }
    }

    private void DamageEnemiesWithIce()
    {
        var enemies = Physics2D.OverlapCircleAll(player.transform.position, 1.5f, whatIsEnemy);

        foreach (var target in enemies)
        {
            var damagable = target.GetComponent<IDamageable>();

            if (damagable == null) continue;

            // reduce health of each enemies 
            var targetGotHit = damagable.TakeDamage(0, iceDamage, ElementType.Ice, player.transform);

            // apply ice effect and play element coroutine effect
            var statusHandler = target.GetComponent<Entity_StatusHandler>();
            statusHandler?.ApplyStatusEffect(ElementType.Ice, effectData);

            // enemy hit vfx
            if (targetGotHit)
                player.vfx.CreateEffectOf(onHitVfx, target.transform);
        }
    }

    public override void Subscribe(Player player)
    {
        base.Subscribe(player);
        player.health.OnTakingDamage += ExecuteEffect; // subscribe the event on taking damage to attacker
    }

    public override void Unsubscribe()
    {
        base.Unsubscribe();
        player.health.OnTakingDamage -= ExecuteEffect;
        player = null; // clear object reference for scriptable object,
                       // since we are checking player health for each damage, unequip/unsubscribe should free up resources  
    }
}