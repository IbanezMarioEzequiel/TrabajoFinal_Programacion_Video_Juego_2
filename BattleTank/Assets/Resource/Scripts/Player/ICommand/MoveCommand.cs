using UnityEngine;

public class MoveCommand : ICommand
{
    private readonly PlayerMovement tanque;
    private readonly Vector2 direccion;

    public MoveCommand(PlayerMovement tanque, Vector2 direccion)
    {
        this.tanque = tanque;
        this.direccion = direccion;
    }

    public void Execute()
    {
        tanque.Mover(direccion);
    }
}
