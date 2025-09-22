using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class Player_Stats : Entity_Stats
{
    // private List<string> activeBuff = new(); // same type of item store only once in list

    private HashSet<string> activeBuff = new(); // use set instead of list to check for repetitive usage
    private Inventory_Player inventory;

    protected override void Awake()
    {
        base.Awake();
        inventory = GetComponent<Inventory_Player>();
    }

    // check if item contained in list
    // public bool CanApplyBuffOf(string source)
    // {
    //     return activeBuff.Contains(source) == false;
    // }
    public bool CanApplyBuffOf(string source)
    {
        return !activeBuff.Contains(source);
    }

    public void ApplyBuff(BuffEffectData[] buffsToAply, float duration, string source)
    {
        StartCoroutine(BuffCo(buffsToAply, duration, source));
    }

    // method of coroutine to simulate the effect of buff lasting duration of time  
    // takes buffsToApply array since one buff can contains multiple modifiers 
    private IEnumerator BuffCo(BuffEffectData[] buffsToApply, float duration, string source)
    {
        activeBuff.Add(source); // same type of buff can be applied only once during effective time

        // apply modifier in current buff to all corresponding modifier of player's properties 
        foreach (var buff in buffsToApply) GetStatByType(buff.type).AddModifier(buff.value, source);

        yield return new WaitForSeconds(duration); // buff effect duration  

        foreach (var buff in buffsToApply) GetStatByType(buff.type).RemoveModifier(source);

        inventory.TriggerUpdateUI(); // update the character stat in ui
        activeBuff.Remove(source); // end of current round, buff can be applied again 
    }
}