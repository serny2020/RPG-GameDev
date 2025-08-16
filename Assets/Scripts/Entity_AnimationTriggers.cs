using UnityEngine;

public class Entity_AnimationTriggers : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    // turn on attack
    public void CurrentStateTrigger()
    {
        entity.CallAnimationTrigger();
    }
}