using UnityEngine;

public class SFXSystem
{
    private AudioSource source;
    private SoundLibrary library;

    public SFXSystem(AudioSource src, SoundLibrary lib)
    {
        source = src;
        library = lib;
    }

    public bool Play(SoundType type)
    {
        if (!library.TryGet(type, out SoundData data))
        {
            Debug.LogWarning($"[SFXSystem] El sonido {type} no esta configurado en la biblioteca.");
            return false;
        }

        source.PlayOneShot(data.Clip, data.Volume);
        return true;
    }
}

