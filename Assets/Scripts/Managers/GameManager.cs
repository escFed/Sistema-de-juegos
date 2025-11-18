using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        MainMenu,
        Stage1,
        Stage2,
        Win,
        Lose
    }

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
    }

    public void ChangeState(GameState newState)
    {
        if (CurrentState == newState) 
            return;
        CurrentState = newState;
        Debug.Log($"[GameManager] Estado cambiado a: {newState}");

        OnGameStateChanged?.Invoke(newState);
        
        switch (newState)
        {
            case GameState.MainMenu:
                SceneManager.LoadScene("MainMenu");
                break;
            case GameState.Stage1:
                SceneManager.LoadScene("LV1");
                break;
            case GameState.Stage2:
                SceneManager.LoadScene("LV2");
                break;
            case GameState.Win:
                SceneManager.LoadScene("WinScene");
                break;
            case GameState.Lose:
                SceneManager.LoadScene("GameOver");
                break;
        }
    }

}
 
