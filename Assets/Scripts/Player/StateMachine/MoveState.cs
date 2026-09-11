using UnityEngine;
using UnityEngine.InputSystem;

public class MoveState : IPlayerState
{
    public void OnEnter(Player player)
    {
        Debug.Log("Jugador en movimiento");
    }

    public void OnUpdate(Player player)
    {
        if (!player.Controller.IsMoving)
        {
            player.ChangeState(new IdleState());
            return;
        }
    }

    public void OnExit(Player player)
    {
        player.Controller.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }
}

