using UnityEngine;
using UnityEngine.InputSystem;

public class ShootState : IPlayerState
{
    public void OnEnter(Player player)
    {
        Debug.Log("Jugador disparando");
        WeaponManager.Instance.Shoot();
    }

    public void OnUpdate(Player player)
    {
        if (Mouse.current.leftButton.isPressed)
        {
            WeaponManager.Instance.Shoot();
        }
        else
        {
            if (player.Controller.IsMoving)
                player.ChangeState(new MoveState());
            else
                player.ChangeState(new IdleState());
        }
    }

    public void OnExit(Player player) { }
}

