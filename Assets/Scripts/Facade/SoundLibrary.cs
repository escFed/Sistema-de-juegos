using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/SoundLibrary")]
public class SoundLibrary : ScriptableObject
{
    [SerializeField] private List<SoundData> sounds = new List<SoundData>();

    private Dictionary<SoundType, SoundData> map;

    private void OnEnable()
    {
        RebuildMap(false);
    }

    private void OnValidate()
    {
        RebuildMap(true);
    }

    public SoundData Get(SoundType type)
    {
        TryGet(type, out SoundData data);
        return data;
    }

    public bool TryGet(SoundType type, out SoundData data)
    {
        if (map == null)
            RebuildMap(false);

        return map.TryGetValue(type, out data);
    }

    private void RebuildMap(bool logWarnings)
    {
        map = new Dictionary<SoundType, SoundData>();

        if (sounds == null)
            return;

        foreach (SoundData sound in sounds)
        {
            if (sound == null)
            {
                if (logWarnings)
                    Debug.LogWarning("[SoundLibrary] La biblioteca contiene una entrada vacia.", this);

                continue;
            }

            if (sound.Clip == null)
            {
                if (logWarnings)
                    Debug.LogWarning($"[SoundLibrary] {sound.name} no tiene un AudioClip asignado.", sound);

                continue;
            }

            if (map.ContainsKey(sound.Type))
            {
                if (logWarnings)
                    Debug.LogWarning($"[SoundLibrary] El tipo {sound.Type} esta duplicado. Se conservara la primera entrada.", this);

                continue;
            }

            map.Add(sound.Type, sound);
        }
    }
}
