using UnityEngine;

public class MusicSystem
{
    private AudioSource source;
    private SoundLibrary library;

    public MusicSystem(AudioSource src, SoundLibrary lib)
    {
        source = src;
        library = lib;
    }

    public bool Play(SoundType type)
    {
        if (!library.TryGet(type, out SoundData data))
        {
            Debug.LogWarning($"[MusicSystem] La musica {type} no esta configurada en la biblioteca.");
            return false;
        }

        if (source.clip == data.Clip && source.isPlaying)
            return true;

        source.clip = data.Clip;
        source.volume = data.Volume;
        source.loop = true;
        source.Play();
        return true;
    }

    public void Stop()
    {
        source.Stop();
        source.clip = null;
    }
}

