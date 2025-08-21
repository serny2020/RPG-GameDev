using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")] [SerializeField]
    private GameObject attackAlert; // used to show attacking

    public void EnableAttackAlert(bool enable)
    {
        attackAlert.SetActive(enable); // activate the object
    }
}