using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ExperienceCount", menuName = "Progression/Experience Count")]
public class ExperienceCount : ScriptableObject
{
    public event Action<int> ExperienceGained;

    public void Raise(int amount)
    {
        if (amount > 0)
            ExperienceGained?.Invoke(amount);
    }
}
