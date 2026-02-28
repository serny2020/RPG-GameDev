using UnityEngine;

public interface ISaveable
{
    public void LoadData(GameData data);
    public void SaveData(ref GameData data); //ref passing the same object in memory
}