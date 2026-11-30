using Unity.Netcode;
using UnityEngine;

public class LadrilloRed : NetworkBehaviour, IImpactable
{
    private NetworkVariable<bool> destruido = new NetworkVariable<bool>(false);

    private SpriteRenderer dibujo;
    private BoxCollider2D colision;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        colision = GetComponent<BoxCollider2D>();
    }

    public override void OnNetworkSpawn()
    {
        destruido.OnValueChanged += AlCambiarEstado;
        MostrarEstado(destruido.Value);
    }

    public override void OnNetworkDespawn()
    {
        destruido.OnValueChanged -= AlCambiarEstado;
    }

    public void RecibirImpacto()
    {
        if (!IsServer || destruido.Value) return;

        destruido.Value = true;
    }

    private void AlCambiarEstado(bool anterior, bool actual)
    {
        MostrarEstado(actual);
        if(actual) AudioTactico.Emitir(SonidoBT.Impacto);
    }

    private void MostrarEstado(bool estaDestruido)
    {
        dibujo.enabled = !estaDestruido;
        colision.enabled = !estaDestruido;
    }
}
