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

    public void Play(SoundType type)
    {
        var data = library.Get(type);
        if (data == null) return;

        source.PlayOneShot(data.clip, data.volume);
    }
}

