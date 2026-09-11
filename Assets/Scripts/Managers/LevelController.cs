using UnityEngine;

public class LevelController : MonoBehaviour
{
    private void OnEnable()
    {
        GameManager.Instance.OnGameStateChanged += HandleStateChange;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnGameStateChanged -= HandleStateChange;
    }

    private void HandleStateChange(GameState state)
    {
        if (state == GameState.Win || state == GameState.Lose)
        {
            EndGameplay();
        }
    }

    private void EndGameplay()
    {
        Debug.Log("[LevelController] Terminó el nivel → apagando gameplay");

        // 1. Apagar input del player
        if (PlayerController.Instance != null)
            PlayerController.Instance.enabled = false;

        // 2. Apagar manejo de armas
        if (WeaponManager.Instance != null)
            WeaponManager.Instance.enabled = false;

        // 3. Resetear el BulletPool si existe
        if (BulletPool.Instance != null)
            BulletPool.Instance.ResetPool();

        // 4. Destruir el objeto persistente del jugador para reiniciar la proxima run
        if (Player.Instance != null)
            Destroy(Player.Instance.gameObject);
        else if (WeaponManager.Instance != null)
            Destroy(WeaponManager.Instance.gameObject);
    }
}

