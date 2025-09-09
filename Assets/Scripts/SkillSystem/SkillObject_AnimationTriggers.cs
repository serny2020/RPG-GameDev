using UnityEngine;

public class SkillObject_AnimationTriggers : MonoBehaviour
{
    private SkillObject_TimeEcho timeEcho;

    private void Awake()
    {
        timeEcho = GetComponentInParent<SkillObject_TimeEcho>();
    }

    // event trigger that do the damage and corresponding vfx or hop back
    private void AttackTrigger()
    {
        timeEcho.PerformAttack();
    }

    // event trigger that terminate only when index of current animation is equal to the pre-set one
    private void TryTerminate(int currentAttackIndex)
    {
        if (currentAttackIndex == timeEcho.maxAttacks)
            timeEcho.HandleDeath();
    }
}