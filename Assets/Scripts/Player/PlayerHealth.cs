using UnityEngine;

public class PlayerHealth : Health
{
    protected override void Die()
    {
        Debug.Log("Jugador murió");

        base.Die(); 
        GameManager.Instance.ChangeState(GameManager.GameState.Lose);
    }
}


