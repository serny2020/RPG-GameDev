using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class Entity_Health : MonoBehaviour, IDamageable
{
    private bool miniHealthBarActive; // for ui toggling health bar
    public event Action OnTakingDamage; // for special item creating effect on attacker 
    public event Action OnHealthUpdate; // for update heal ui from player

    // [SerializeField] protected float maxHp = 100;
    [SerializeField] protected float currentHealth; // used to calculate the threshold of heavy damage
    public bool isDead { get; private set; }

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

    [Header("Health regen")] [SerializeField]
    private float regenInterval = 1;

    [SerializeField] private bool canRegenerateHealth = true;
    public float lastDamageTaken { get; private set; } // used for healing wisp


    protected bool canTakeDamage = true; // avoid damage while in skill mode

    private Entity_DropManager dropManager; // for dropping items when enemy die

    /*
     * damage effect
     */
    private Entity entity;

    /*
     * player property status
     */
    private Entity_Stats entityStats; // object encapsulate all the additional game properties  
    private Entity_VFX entityVfx; // get the vfx material

    private Slider healthBar; // display health bar of entity 


    // initialization
    protected virtual void Awake()
    {
        // set up reference connection of all objects before the game start
        entityVfx = GetComponent<Entity_VFX>();
        // get the entity
        entity = GetComponent<Entity>();
        entityStats = GetComponent<Entity_Stats>(); // get the stats system 
        healthBar = GetComponentInChildren<Slider>(); // get the unity UI slider for health bar
        dropManager = GetComponent<Entity_DropManager>();

        SetupHealth();
    }

    private void SetupHealth()
    {
        if (entityStats == null) return; // if no health is attached return, this is for shadow entity 
        currentHealth = entityStats.GetMaxHealth();
        OnHealthUpdate += UpdateHealthBar; // register event for updating health ui

        // currentHp = maxHp;
        UpdateHealthBar(); // initialize the health bar
        InvokeRepeating(nameof(RegenerateHealth), 0,
            regenInterval); // 0 delay of start, regenInterval between each occurrence 
    }

    // takeDamage method takes damage point and location of object doing the attack
    // taking account of elemental factors
    public virtual bool TakeDamage(float damage, float elementalDamage, ElementType element, Transform damageDealer)
    {
        // player invincible while in skill mode
        if (isDead || canTakeDamage == false) return false;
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
                : 0; // get the armor reduction info. from opponent, doing more damage if there is reduction 

        // armor resistance
        var mitigation =
            entityStats != null
                ? entityStats.GetArmorMitigation(armorReduction)
                : 0; // armor protection, taking into reduction factor
        var resistance = entityStats != null ? entityStats.GetElementalResistance(element) : 0;
        var physicalDamageTaken = damage * (1 - mitigation); // physical damage received, after armor protection

        // element damage resistance
        var elementalDamageTaken = elementalDamage * (1 - resistance); // elemental damage taken with resistance

        TakeKnockback(damageDealer, physicalDamageTaken);
        ReduceHealth(physicalDamageTaken + elementalDamageTaken);
        // Debug.Log("Elemental Damage taken: " + elementalDamageTaken + " - element: " + element);
        lastDamageTaken = physicalDamageTaken + elementalDamageTaken; // for healing wisp

        OnTakingDamage?.Invoke(); // effect on attackers (trigger event)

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
        if (entityStats == null)
            return false; // if no entity health is attached, this is used for shadow health to avoid null reference 
        else
            return Random.Range(0, 100) < entityStats.GetEvasion();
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

    public void ReduceHealth(float damage)
    {
        currentHealth -= damage;
        entityVfx?.PlayOnDamageVfx(); // play the damage coroutine animation 
        // maxHp -= damage;
        // UpdateHealthBar(); // update the health bar when damage  
        OnHealthUpdate?.Invoke(); // notify to update health ui
        // if (maxHp < 0) Die();
        if (currentHealth <= 0) Die();
    }

    // implementation of regenerating health
    public void IncreaseHealth(float healAmount)
    {
        if (isDead) return;
        var newHealth = currentHealth + healAmount;
        var maxHealth = entityStats.GetMaxHealth();

        currentHealth = Mathf.Min(maxHealth, newHealth); // clamp the amount of health regeneration to be within max
        // UpdateHealthBar();
        OnHealthUpdate?.Invoke(); // notify action for UpdateHealthBar() event
    }

    /*
     * Health regen related method
     */
    // method to regenerate health
    private void RegenerateHealth()
    {
        if (canRegenerateHealth == false) return;
        var regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount);
    }


    protected virtual void Die()
    {
        isDead = true;
        entity.EntityDeath();
        dropManager?.DropItems(); // drop items when died 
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
        if (entityStats == null) return false; // avoid null ptr for shadow entity
        else
            return damage / entityStats.GetMaxHealth() > heavyDamageThreshold;
        // return damage / maxHp > heavyDamageThreshold;
    }

    // method to update health bar
    private void UpdateHealthBar()
    {
        if (healthBar == null && healthBar.transform.parent.gameObject.activeSelf == false) return;
        // healthBar.value =
        //     currentHp / maxHp;
        healthBar.value =
            currentHealth / entityStats
                .GetMaxHealth(); // assign the health bar value as percentage between current and full (max)
    }

    // toggle health bar in UI
    public void EnableHealthBar(bool enable) => healthBar?.transform.parent.gameObject.SetActive(enable);
    
    // method to get current health percentage
    public float GetHealthPercent()
    {
        return currentHealth / entityStats.GetMaxHealth();
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }

    // method used by teleport and rewind to set health to the percentage passed to it
    public void SetHealthToPercent(float percent)
    {
        currentHealth = entityStats.GetMaxHealth() * Mathf.Clamp01(percent); // set current health
        // UpdateHealthBar();
        OnHealthUpdate?.Invoke(); // notify action for UpdateHealthBar() event
    }

    // method to avoid damage while in skill mode
    public void SetCanTakeDamage(bool canTakeDamage)
    {
        this.canTakeDamage = canTakeDamage;
    }
}