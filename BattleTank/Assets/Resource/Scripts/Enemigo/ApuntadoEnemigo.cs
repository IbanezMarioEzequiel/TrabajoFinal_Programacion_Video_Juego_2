using UnityEngine;

public class ApuntadoEnemigo : MonoBehaviour
{
    private enum ModoApuntado { DefenderObjetivoBase, SeguirJugador }

    [SerializeField] private ModoApuntado modo;
    [SerializeField] private Transform visual;
    [SerializeField] private Transform baseProtegida;
    [SerializeField] private Transform jugador;

    private IEstrategiaApuntado estrategia;

    private void Awake()
    {
        if (modo == ModoApuntado.SeguirJugador)
            estrategia = new SeguirAlJugador(jugador);
        else
            estrategia = new ApuntarABase(baseProtegida.position);
    }

    private void Update()
    {
        Vector2 origen = visual.position;
        Vector2 diferencia = estrategia.ElegirObjetivo() - origen;

        if (diferencia.sqrMagnitude < 0.0001f) return;

        // Elegimos uno de los cuatro sentidos, como en el movimiento del tanque.
        if (Mathf.Abs(diferencia.x) > Mathf.Abs(diferencia.y))
            visual.up = diferencia.x > 0 ? Vector2.right : Vector2.left;
        else
            visual.up = diferencia.y > 0 ? Vector2.up : Vector2.down;
    }
}