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

    private void HandleStateChange(GameManager.GameState state)
    {
        if (state == GameManager.GameState.Win || state == GameManager.GameState.Lose)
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

        // 4. (Opcional) Destruir al player para evitar follow o errores
        if (Player.Instance != null)
            Destroy(Player.Instance.gameObject);
    }
}

