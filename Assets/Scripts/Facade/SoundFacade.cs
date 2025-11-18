using UnityEngine;

public class SoundFacade : MonoBehaviour
{
    public static SoundFacade Instance { get; private set; }

    [Header("Library")]
    public SoundLibrary library;

    [Header("AudioSources")]
    public AudioSource sfxSource;
    public AudioSource musicSource;
    public AudioSource uiSource;

    private SFXSystem sfx;
    private MusicSystem music;
    private UISoundSystem ui;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        sfx = new SFXSystem(sfxSource, library);
        music = new MusicSystem(musicSource, library);
        ui = new UISoundSystem(uiSource, library);
    }

    public static void PlaySFX(SoundType type) => Instance.sfx.Play(type);
    public static void PlayMusic(SoundType type) => Instance.music.Play(type);
    public static void PlayUI(SoundType type) => Instance.ui.Play(type);
}

