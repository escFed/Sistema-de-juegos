using UnityEngine;

public class IdleState : IPlayerState
{
    public void OnEnter(Player player)
    {
        player.Controller.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        Debug.Log("Jugador en Idle");
    }

    public void OnUpdate(Player player)
    {
        if (player.Controller.IsMoving)
            player.ChangeState(new MoveState());
    }

    public void OnExit(Player player) { }
}


