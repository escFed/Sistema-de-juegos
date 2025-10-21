using UnityEngine;

[System.Serializable]
public class PlayerMemento
{
    public Vector3 position;
    public float health;
}

public static class PlayerMemory
{
    public static PlayerMemento Save(Player player)
    {
        return new PlayerMemento
        {
            position = player.transform.position,
            health = player.Health.CurrentHealth
        };
    }

    public static void Load(Player player, PlayerMemento memento)
    {
        player.transform.position = memento.position;
        player.Health.Heal(memento.health - player.Health.CurrentHealth);
    }
}

