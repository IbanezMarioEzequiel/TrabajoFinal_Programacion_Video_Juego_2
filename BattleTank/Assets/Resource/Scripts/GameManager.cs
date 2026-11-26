using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BaseProtegida baseProtegida;

    [SerializeField] private BaseProtegida baseEnemiga;

    [SerializeField] private PlayerController inputJugador;
    [SerializeField] private PoolBalas poolBalas;
    [SerializeField] private VidaTanque vidaJugador;
    [SerializeField] private DisparoAutomatico disparoEnemigo;

    private bool partidaTerminada;

    private void OnEnable()
    {
        baseProtegida.Destruida += Perder;
        baseEnemiga.Destruida += Ganar;
        vidaJugador.Destruido += PerderPorJugador;
    }

    private void OnDisable()
    {
        baseProtegida.Destruida -= Perder;
        baseEnemiga.Destruida -= Ganar;
        vidaJugador.Destruido -= PerderPorJugador;
    }

    private void Ganar()
    {
        TerminarPartida("¡Victoria! Destruiste la base enemiga.");
    }

    private void Perder()
    {
        TerminarPartida("Derrota. Destruyeron la base.");
    }
    private void PerderPorJugador()
    {
        TerminarPartida("Derrota. Destruyeron tu tanque.");
    }
    private void TerminarPartida(string mensaje)
    {
        if (partidaTerminada) return;

        partidaTerminada = true;
        inputJugador.enabled = false;
        poolBalas.gameObject.SetActive(false);
        disparoEnemigo.enabled = false;

        Debug.Log(mensaje, this);
    }
}