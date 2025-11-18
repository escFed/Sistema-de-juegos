using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundLibrary")]
public class SoundLibrary : ScriptableObject
{
    public List<SoundData> sounds;

    private Dictionary<SoundType, SoundData> map;

    private void OnEnable()
    {
        map = new Dictionary<SoundType, SoundData>();
        foreach (var s in sounds)
            map[s.type] = s;
    }

    public SoundData Get(SoundType type)
    {
        map.TryGetValue(type, out var data);
        return data;
    }
}
