using UnityEngine;

public class SoundFacade : MonoBehaviour
{
    public static SoundFacade Instance { get; private set; }

    [Header("Library")]
    [SerializeField] private SoundLibrary library;

    [Header("AudioSources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource uiSource;

    private SFXSystem sfx;
    private MusicSystem music;
    private UISoundSystem ui;
    private MusicDirector musicDirector;
    private static bool missingInstanceWarningShown;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (!HasValidConfiguration())
        {
            enabled = false;
            return;
        }

        Instance = this;
        missingInstanceWarningShown = false;
        DontDestroyOnLoad(gameObject);

        sfx = new SFXSystem(sfxSource, library);
        music = new MusicSystem(musicSource, library);
        ui = new UISoundSystem(uiSource, library);

        musicDirector = new MusicDirector(PlayMusic, StopMusic);
        musicDirector.Enable();
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        musicDirector?.Disable();
        Instance = null;
    }

    public static void PlaySFX(SoundType type)
    {
        if (TryGetInstance(out SoundFacade facade))
            facade.sfx.Play(type);
    }

    public static void PlayMusic(SoundType type)
    {
        if (TryGetInstance(out SoundFacade facade))
            facade.music.Play(type);
    }

    public static void PlayUI(SoundType type)
    {
        if (TryGetInstance(out SoundFacade facade))
            facade.ui.Play(type);
    }

    public static void StopMusic()
    {
        if (TryGetInstance(out SoundFacade facade))
            facade.music.Stop();
    }

    private bool HasValidConfiguration()
    {
        if (library != null && sfxSource != null && musicSource != null && uiSource != null)
            return true;

        Debug.LogError("[SoundFacade] Faltan la biblioteca o uno de los AudioSource requeridos.", this);
        return false;
    }

    private static bool TryGetInstance(out SoundFacade facade)
    {
        facade = Instance;

        if (facade != null)
            return true;

        if (!missingInstanceWarningShown)
        {
            Debug.LogWarning("[SoundFacade] No existe una instancia activa. Inicia el juego desde MainMenu.");
            missingInstanceWarningShown = true;
        }

        return false;
    }
}