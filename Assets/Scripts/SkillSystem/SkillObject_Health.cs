using UnityEngine;

public class SkillObject_Health : Entity_Health
{
    // method that trigger the die when shadow's health go zero
    protected override void Die()
    {
        var timeEcho = GetComponent<SkillObject_TimeEcho>();
        timeEcho.HandleDeath();
    }
}