using UnityEngine;

[CreateAssetMenu(menuName = "Player/Player Data")]
public class PlayerData : ScriptableObject
{
    [Header("Base stats")]
    public float maxHealth = 100f;
    public float moveSpeed = 5f;

    [Header("Progress")]
    public int level = 1;
    public int experience = 0;

    [Header("equipped weapon")]
    public string equippedWeaponName = "Pistol";

    [Header("Player State")]
    public string currentState = "Idle";
}
