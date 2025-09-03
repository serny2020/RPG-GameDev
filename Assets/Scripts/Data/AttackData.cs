public class AttackData
{
    public ElementalEffectData effectData;
    public ElementType element;
    public float elementalDamage;
    public bool isCrit;
    public float physicalDamage;

    // constructor
    public AttackData(Entity_Stats entityStats, DamageScaleData scaleData)
    {
        physicalDamage = entityStats.GetPhysicalDamage(out isCrit, scaleData.physical);
        elementalDamage = entityStats.GetElementalDamage(out element, scaleData.elemental);

        effectData = new ElementalEffectData(entityStats, scaleData);
    }
}