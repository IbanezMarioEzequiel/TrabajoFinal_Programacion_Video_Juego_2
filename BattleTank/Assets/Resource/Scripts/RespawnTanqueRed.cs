using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

[RequireComponent(typeof(VidaTanqueRed))]
public class RespawnTanqueRed : NetworkBehaviour
{
    [SerializeField, Min(0.1f)] private float demora = 3f;

    private VidaTanqueRed vida;
    private PlayerMovement movimiento;
    private Rigidbody2D cuerpo;
    private NetworkTransform transformRed;
    private AparicionTanquesRed puntos;
    private PartidaRed partida;

    private double reaparecerEn;

    private void Awake()
    {
        vida = GetComponent<VidaTanqueRed>();
        movimiento = GetComponent<PlayerMovement>();
        cuerpo = GetComponent<Rigidbody2D>();
        transformRed = GetComponent<NetworkTransform>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        puntos = NetworkManager.GetComponent<AparicionTanquesRed>();
        partida = FindFirstObjectByType<PartidaRed>();
        vida.DestruidoEnServidor += ProgramarReaparicion;
    }

    public override void OnNetworkDespawn()
    {
        vida.DestruidoEnServidor -= ProgramarReaparicion;
    }

    private void ProgramarReaparicion()
    {
        movimiento.Detener();
        reaparecerEn = NetworkManager.ServerTime.Time + demora;
    }

    private void FixedUpdate()
    {
        if (!IsSpawned || !IsServer) return;
        if (vida.EstaVivo || partida.Terminada) return;
        if (NetworkManager.ServerTime.Time < reaparecerEn) return;

        Transform punto = puntos.ObtenerPunto(OwnerClientId);

        movimiento.Detener();
        cuerpo.position = punto.position;
        transformRed.Teleport(
            punto.position,
            Quaternion.identity,
            transform.localScale
        );

        bool esAzul = OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId;
        movimiento.Orientar(esAzul ? Vector2.up : Vector2.down);

        vida.RestaurarVida();
    }
}