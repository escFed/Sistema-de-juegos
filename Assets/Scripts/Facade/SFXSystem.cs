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

    public void Play(SoundType type)
    {
        var data = library.Get(type);
        if (data == null) return;

        source.PlayOneShot(data.clip, data.volume);
    }
}

