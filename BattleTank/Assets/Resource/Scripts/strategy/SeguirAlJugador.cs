using UnityEngine;

public class SeguirAlJugador : IEstrategiaApuntado
{
    private readonly Transform jugador;

    public SeguirAlJugador(Transform jugador)
    {
        this.jugador = jugador;
    }

    public Vector2 ElegirObjetivo()
    {
        return jugador.position;
    }
}
