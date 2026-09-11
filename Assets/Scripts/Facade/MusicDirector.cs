using System;
using UnityEngine.SceneManagement;

public class MusicDirector
{
    private Action<SoundType> playMusic;
    private Action stopMusic;
    private bool isEnabled;

    public MusicDirector(Action<SoundType> playMusic, Action stopMusic)
    {
        this.playMusic = playMusic;
        this.stopMusic = stopMusic;
    }

    public void Enable()
    {
        if (isEnabled)
            return;

        SceneManager.sceneLoaded += HandleSceneLoaded;
        isEnabled = true;
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    public void Disable()
    {
        if (!isEnabled)
            return;

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        isEnabled = false;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayForScene(scene.name);
    }

    private void PlayForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
                playMusic(SoundType.MusicMain);
                break;
            case "LV1":
            case "LV2":
                playMusic(SoundType.MusicBattle);
                break;
            default:
                stopMusic();
                break;
        }
    }
}