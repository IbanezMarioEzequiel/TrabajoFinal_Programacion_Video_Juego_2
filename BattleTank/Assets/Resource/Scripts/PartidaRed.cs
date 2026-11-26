using Unity.Netcode;
using UnityEngine;

public class PartidaRed : NetworkBehaviour
{
    private enum Resultado : byte
    {
        EnJuego,
        GanaAzul,
        GanaRojo
    }

    [SerializeField] private VidaBaseRed baseAzul;
    [SerializeField] private VidaBaseRed baseRoja;

    private NetworkVariable<Resultado> resultado =
        new NetworkVariable<Resultado>(
            Resultado.EnJuego,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public bool Terminada => resultado.Value != Resultado.EnJuego;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        baseAzul.DestruidaEnServidor += AlCaerBaseAzul;
        baseRoja.DestruidaEnServidor += AlCaerBaseRoja;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsServer) return;

        baseAzul.DestruidaEnServidor -= AlCaerBaseAzul;
        baseRoja.DestruidaEnServidor -= AlCaerBaseRoja;
    }

    private void AlCaerBaseAzul()
    {
        Finalizar(Resultado.GanaRojo);
    }

    private void AlCaerBaseRoja()
    {
        Finalizar(Resultado.GanaAzul);
    }

    private void Finalizar(Resultado ganador)
    {
        if (Terminada) return;

        resultado.Value = ganador;
    }

    private void OnGUI()
    {
        if (!IsSpawned || !IsClient || !Terminada) return;

        // En tu duelo actual el host es azul y el cliente es rojo.
        bool gane = IsHost
            ? resultado.Value == Resultado.GanaAzul
            : resultado.Value == Resultado.GanaRojo;

        Rect cartel = new Rect((Screen.width - 220f) / 2f, 20f, 220f, 40f);
        GUI.Box(cartel, gane ? "¡VICTORIA!" : "DERROTA");
    }
}