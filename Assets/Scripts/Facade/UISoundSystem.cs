using UnityEngine;

public class UISoundSystem
{
    private AudioSource source;
    private SoundLibrary library;

    public UISoundSystem(AudioSource src, SoundLibrary lib)
    {
        source = src;
        library = lib;
    }

    public bool Play(SoundType type)
    {
        if (!library.TryGet(type, out SoundData data))
        {
            Debug.LogWarning($"[UISoundSystem] El sonido {type} no esta configurado en la biblioteca.");
            return false;
        }

        source.PlayOneShot(data.Clip, data.Volume);
        return true;
    }
}

