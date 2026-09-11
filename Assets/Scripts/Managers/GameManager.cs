using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    public Action<GameState> OnGameStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SynchronizeState(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        if (Instance != this)
            return;

        SceneManager.sceneLoaded -= HandleSceneLoaded;
        Instance = null;
    }

    public void ChangeState(GameState newState)
    {
        if (!TryGetSceneName(newState, out string sceneName))
        {
            Debug.LogError($"[GameManager] No hay una escena configurada para el estado {newState}.");
            return;
        }

        SetState(newState);

        if (SceneManager.GetActiveScene().name != sceneName)
            SceneManager.LoadScene(sceneName);
    }

    public void CompleteCurrentStage()
    {
        switch (CurrentState)
        {
            //case GameState.Stage1:
            //    ChangeState(GameState.Stage2);
            //    break;
            case GameState.Stage1:
                ChangeState(GameState.Win);
                break;
            default:
                Debug.LogError($"[GameManager] El estado {CurrentState} no es un nivel completable.");
                break;
        }
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SynchronizeState(scene);
    }

    private void SynchronizeState(Scene scene)
    {
        if (TryGetState(scene.name, out GameState sceneState))
            SetState(sceneState);
    }

    private void SetState(GameState newState)
    {
        if (CurrentState == newState)
            return;

        CurrentState = newState;
        Debug.Log($"[GameManager] Estado cambiado a: {newState}");
        OnGameStateChanged?.Invoke(newState);
    }

    private static bool TryGetSceneName(GameState state, out string sceneName)
    {
        switch (state)
        {
            case GameState.MainMenu:
                sceneName = "MainMenu";
                return true;
            case GameState.Stage1:
                sceneName = "LV1";
                return true;
            case GameState.Stage2:
                sceneName = "LV2";
                return true;
            case GameState.Win:
                sceneName = "WinScene";
                return true;
            case GameState.Lose:
                sceneName = "GameOver";
                return true;
            default:
                sceneName = string.Empty;
                return false;
        }
    }

    private static bool TryGetState(string sceneName, out GameState state)
    {
        switch (sceneName)
        {
            case "MainMenu":
                state = GameState.MainMenu;
                return true;
            case "LV1":
                state = GameState.Stage1;
                return true;
            case "LV2":
                state = GameState.Stage2;
                return true;
            case "WinScene":
                state = GameState.Win;
                return true;
            case "GameOver":
                state = GameState.Lose;
                return true;
            default:
                state = default;
                return false;
        }
    }
}
