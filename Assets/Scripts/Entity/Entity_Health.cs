using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour, IDamageable
{
    // [SerializeField] protected float maxHp = 100;
    [SerializeField] protected float currentHp; // used to calculate the threshold of heavy damage
    [SerializeField] protected bool isDead;

    [Header("On Damage Knockback")] [SerializeField]
    protected Vector2 knockbackPower = new(1.5f, 2.5f);

    [SerializeField] private float knockbackDuration = .2f;

    /*
     * heavy damage (when current health is greater than threshold, do the heavy one
     */
    [Header("On Heavy Damage")] [SerializeField]
    protected Vector2 heavyKnockbackPower = new(7, 7);

    [SerializeField] private float heavyKnockbackDuration = .5f;

    [SerializeField] protected float heavyDamageThreshold = .3f;

    /*
     * damage effect
     */
    private Entity entity;
    private Entity_VFX entityVfx; // get the vfx material

    private Slider healthBar; // display health bar of entity 

    /*
     * player property status
     */
    private Entity_Stats stats; // object encapsulate all the additional game properties  


    // initialization
    protected virtual void Awake()
    {
        // set up reference connection of all objects before the game start
        entityVfx = GetComponent<Entity_VFX>();
        // get the entity
        entity = GetComponent<Entity>();
        stats = GetComponent<Entity_Stats>(); // get the stats system 
        healthBar = GetComponentInChildren<Slider>(); // get the unity UI slider for health bar
        currentHp = stats.GetMaxHealth();
        // currentHp = maxHp;
        UpdateHealthBar(); // initialize the health bar
    }

    // takeDamage method takes damage point and location of object doing the attack
    // taking account of elemental factors
    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        if (isDead) return false;
        // evade the attack
        if (AttackEvaded())
        {
            Debug.Log($"{gameObject.name} evade the attack!");
            return false;
        }

        var attackerStats = damageDealer.GetComponent<Entity_Stats>(); // get the opponent info 
        var armorReduction =
            attackerStats != null
                ? attackerStats.GetArmorReduction()
                : 0; // get the armor reduction info. from opponent

        // armor resistance
        var mitigation = stats.GetArmorMitigation(armorReduction); // armor protection, taking into reduction factor
        var physicalDamageTaken = damage * (1 - mitigation); // physical damage received, after armor protection

        // element damage resistance
        var resistance = stats.GetElementalResistance(element);
        var elementalDamageTaken = elementalDamage * (1 - resistance); // elemental damage taken with resistance

        TakeKnockback(damageDealer, physicalDamageTaken);
        ReduceHp(physicalDamageTaken + elementalDamageTaken);
        Debug.Log("Elemental Damage taken: " + elementalDamageTaken + " - element: " + element);

        return true;
    }

    // method do the entity knockback when attacked 
    private void TakeKnockback(Transform damageDealer, float finalDamage)
    {
        var knockback =
            CalculateKnockback(finalDamage,
                damageDealer); // calculate the knockback effect, including heavy damage modifier
        var duration = CalculateDuration(finalDamage); // Check whether it's heavy-damage duration or regular damage
        entity?.ReceiveKnockback(knockback, knockbackDuration); // play the knockback coroutine animation
    }

    private bool AttackEvaded()
    {
        return Random.Range(0, 100) < stats.GetEvasion();
    }

    // calculate the knockback effect, apply opposite speed to the damaged object facing direction
    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        var direction = damageDealer.position.x > transform.position.x ? -1 : 1; // move to the direction of damage 
        // var knockback = knockbackPower;
        var knockback = IsHeavyDamage(damage) ? heavyKnockbackPower : knockbackPower;
        knockback.x = direction * knockback.x;
        return knockback;
    }

    protected void ReduceHp(float damage)
    {
        entityVfx?.PlayOnDamageVfx(); // play the damage coroutine animation 
        // maxHp -= damage;
        currentHp -= damage;
        // if (maxHp < 0) Die();
        UpdateHealthBar(); // update the health bar when damage  
        if (currentHp <= 0) Die();
    }

    private void Die()
    {
        isDead = true;
        entity.EntityDeath();
    }

    /*
     * Heavy damage related method
     */
    private float CalculateDuration(float damage)
    {
        return IsHeavyDamage(damage) ? heavyKnockbackDuration : knockbackDuration;
    }

    private bool IsHeavyDamage(float damage)
    {
        return damage / stats.GetMaxHealth() > heavyDamageThreshold;
        // return damage / maxHp > heavyDamageThreshold;
    }

    // method to update health bar
    private void UpdateHealthBar()
    {
        if (healthBar == null) return;
        // healthBar.value =
        //     currentHp / maxHp;
        healthBar.value =
            currentHp / stats
                .GetMaxHealth(); // assign the health bar value as percentage between current and full (max)
    }
}