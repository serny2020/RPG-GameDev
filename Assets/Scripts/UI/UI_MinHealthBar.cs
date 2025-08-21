using UnityEngine;

public class UI_MinHealthBar : MonoBehaviour
{
    // define behavior of health bar slider 
    private Entity entity; // get the parent object

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    private void OnEnable()
    {
        entity.OnFlipped += HandleFlip; // subscript methods when event invoked
    }

    private void OnDisable()
    {
        entity.OnFlipped -=
            HandleFlip; // unsubscript methods, after method finished so method won't be called every frame within Update() 
    }

    private void HandleFlip()
    {
        // remind the rotation as default 
        transform.rotation = Quaternion.identity;
    }
}