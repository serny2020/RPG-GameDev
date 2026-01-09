using UnityEngine;

// class that defining the logic of items
public class ItemEffect_DataSO : ScriptableObject
{
    [TextArea] public string effectDescription;

    protected Player
        player; // get player stat for special item (used by ice blast checking player health and health on damage to regen

    // function takes player to get its status
    // public virtual bool CanBeUsed()
    public virtual bool CanBeUsed(Player player)
    {
        return true;
    }

    public virtual void ExecuteEffect()
    {
    }

    public virtual void Subscribe(Player player)
    {
        this.player = player;
    }

    public virtual void Unsubscribe()
    {
    }
}