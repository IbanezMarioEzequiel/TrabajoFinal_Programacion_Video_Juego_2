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
        resultado.OnValueChanged += AlCambiarResultado;
        if (!IsServer) return;

        baseAzul.DestruidaEnServidor += AlCaerBaseAzul;
        baseRoja.DestruidaEnServidor += AlCaerBaseRoja;
    }

    public override void OnNetworkDespawn()
    {
        resultado.OnValueChanged -= AlCambiarResultado;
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

    void AlCambiarResultado(Resultado previo,Resultado actual)
    {
        if(actual==Resultado.EnJuego) return;
        bool victoria=IsHost ? actual==Resultado.GanaAzul : actual==Resultado.GanaRojo;
        AudioTactico.Emitir(victoria?SonidoBT.Victoria:SonidoBT.Derrota);
    }
    void OnGUI()
    {
        if(!IsSpawned || !IsClient) return;
        string equipo=IsHost?"AZUL":"ROJO";
        GUI.Box(new Rect(12,12,290,48),"DUELO PvP  /  EQUIPO "+equipo+
            "\nBase azul  "+baseAzul.Resistencia+"/3     Base roja  "+baseRoja.Resistencia+"/3");
        if(!Terminada) return;
        bool gane=IsHost ? resultado.Value==Resultado.GanaAzul : resultado.Value==Resultado.GanaRojo;
        GUI.Box(new Rect((Screen.width-290)*.5f,(Screen.height-56)*.5f,290,56),
            gane?"VICTORIA\nDestruiste la base rival.":"DERROTA\nCayó tu base.");
    }
}
