public class ShootState : IPlayerState
{
    public void OnEnter(Player player) { }

    public void OnUpdate(Player player)
    {
        if (player.Controller.IsMoving)
            player.ChangeState(new MoveState());
        else
            player.ChangeState(new IdleState());
    }

    public void OnExit(Player player) { }
}

