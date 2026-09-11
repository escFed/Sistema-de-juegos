using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerMemento
{
    public Vector3 position;
    public float health;

    public string equippedWeaponName;
    public int level;
    public int experience;
    public List<UpgradeStack> upgradeStacks = new List<UpgradeStack>();
}

public static class PlayerMemory
{
    private const string saveKey = "Player_Memento";

    public static void Save(PlayerMemento memento)
    {
        string json = JsonUtility.ToJson(memento);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
    }

    public static PlayerMemento Load()
    {
        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            return JsonUtility.FromJson<PlayerMemento>(json);
        }
        return null;
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(saveKey);
    }
}

