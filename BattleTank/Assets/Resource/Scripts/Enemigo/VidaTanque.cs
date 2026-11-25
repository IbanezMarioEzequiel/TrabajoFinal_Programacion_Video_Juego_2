using System;
using System.Collections;
using UnityEngine;

public class VidaTanque : MonoBehaviour, IImpactable
{
    [SerializeField, Min(1)] private int vidaInicial = 2;
    [SerializeField, Min(0f)] private float segundosDeProteccion = 0f;

    public event Action Destruido;

    private readonly IEstadoVidaTanque invulnerable = new EstadoInvulnerable();
    private readonly IEstadoVidaTanque vulnerable = new EstadoVulnerable();

    private IEstadoVidaTanque estadoActual;
    private int vidaActual;

    private void Awake()
    {
        vidaActual = vidaInicial;
        estadoActual = segundosDeProteccion > 0f ? invulnerable : vulnerable;
    }

    private IEnumerator Start()
    {
        if (segundosDeProteccion <= 0f) yield break;

        Debug.Log($"{name}: protección inicial activa.", this);
        yield return new WaitForSeconds(segundosDeProteccion);

        estadoActual = vulnerable;
        Debug.Log($"{name}: terminó la protección.", this);
    }

    public void RecibirImpacto()
    {
        estadoActual.RecibirImpacto(this);
    }

    internal void PerderUnPuntoDeVida()
    {
        if (vidaActual <= 0) return;

        vidaActual--;
        Debug.Log($"{name} recibió un impacto. Vida: {vidaActual}", this);

        if (vidaActual == 0)
        {
            Destruido?.Invoke();
            gameObject.SetActive(false);
        }
    }
}