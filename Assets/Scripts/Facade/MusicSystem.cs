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

    public void Play(SoundType type)
    {
        var data = library.Get(type);
        if (data == null) return;

        source.clip = data.clip;
        source.volume = data.volume;
        source.loop = true;
        source.Play();
    }

    public void Stop()
    {
        source.Stop();
    }
}

