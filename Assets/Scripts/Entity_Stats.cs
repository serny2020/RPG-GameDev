using UnityEngine;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stat vitality;

    public float GetMaxHealth()
    {
        var baseHp = maxHealth.GetValue();
        var bonusHp = vitality.GetValue();

        return baseHp + bonusHp;
    }
}