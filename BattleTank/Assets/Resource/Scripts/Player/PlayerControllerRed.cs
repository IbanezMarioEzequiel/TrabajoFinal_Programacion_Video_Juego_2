using System;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerControllerRed : NetworkBehaviour
{
    private enum Direccion : byte
    {
        Quieto, Arriba, Abajo, Izquierda, Derecha
    }

    private readonly ICommand[] comandos = new ICommand[5];
    private Direccion ultimaEnviada;
    private Direccion direccionServidor;

    private ICommand comandoDisparar;

    [SerializeField] private Transform puntoDisparo;
    [SerializeField, Min(0.1f)] private float intervaloDisparo = 0.3f;

    [SerializeField] private LayerMask objetivosDelAzul;
    [SerializeField] private LayerMask objetivosDelRojo;
    private PoolBalas poolVisual;
    private double proximoDisparo;

    private PartidaRed partida;

    private PlayerMovement tanque;

    private VidaTanqueRed vidaTanque;

    private void Awake()
    {
        tanque = GetComponent<PlayerMovement>();

        comandos[(int)Direccion.Arriba] = new MoveCommand(tanque, Vector2.up);
        comandos[(int)Direccion.Abajo] = new MoveCommand(tanque, Vector2.down);
        comandos[(int)Direccion.Izquierda] = new MoveCommand(tanque, Vector2.left);
        comandos[(int)Direccion.Derecha] = new MoveCommand(tanque, Vector2.right);

        comandoDisparar = new ComandoDisparar(SolicitarDisparoRpc);

        vidaTanque = GetComponent<VidaTanqueRed>();
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner || partida == null || partida.Terminada) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            comandoDisparar.Execute();
        }

        Direccion actual = LeerDireccion();
        if (actual == ultimaEnviada) return;

        ultimaEnviada = actual;
        EnviarDireccionRpc(actual);

        if (!vidaTanque.EstaVivo)
        {
            ultimaEnviada = Direccion.Quieto;
            return;
        }
    }

    private Direccion LeerDireccion()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (x > 0) return Direccion.Derecha;
        if (x < 0) return Direccion.Izquierda;
        if (y > 0) return Direccion.Arriba;
        if (y < 0) return Direccion.Abajo;
        return Direccion.Quieto;
    }
    private void SolicitarDisparoRpc()
    {
        DispararEnServidorRpc();
    }

    [Rpc(SendTo.Server)]
    private void DispararEnServidorRpc(RpcParams rpc = default)
    {
        if (rpc.Receive.SenderClientId != OwnerClientId) return;
        if (!vidaTanque.EstaVivo || partida.Terminada) return;
        double ahora = NetworkManager.ServerTime.Time;
        if (ahora < proximoDisparo) return;

        proximoDisparo = ahora + intervaloDisparo;
        MostrarDisparoRpc(puntoDisparo.position, puntoDisparo.rotation);
    }

    [Rpc(SendTo.Server)]
    private void EnviarDireccionRpc(Direccion direccion, RpcParams rpc = default)
    {
        if (rpc.Receive.SenderClientId != OwnerClientId) return;
        if ((byte)direccion > (byte)Direccion.Derecha) return;
        if (!vidaTanque.EstaVivo || partida.Terminada) return;
        direccionServidor = direccion;
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void MostrarDisparoRpc(Vector3 posicion, Quaternion rotacion, RpcParams rpc = default)
    {
        bool esTanqueAzul = OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId;

        LayerMask objetivos = esTanqueAzul ? objetivosDelAzul : objetivosDelRojo;

        AudioTactico.Tocar(true);
        poolVisual.DispararDesde(posicion, rotacion, objetivos);
    }

    public override void OnNetworkSpawn()
    {
        poolVisual = FindFirstObjectByType<PoolBalas>();
        partida = FindFirstObjectByType<PartidaRed>();

        if (poolVisual == null)
        {
            Debug.LogError($"[{name}] No encontré un PoolBalas activo en la escena.", this);
        }

        if (partida == null)
        {
            Debug.LogError($"[{name}] No encontré PartidaRed en la escena.", this);
        }
        if (IsServer)
        {
            bool esAzul = OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId;
            tanque.Orientar(esAzul ? Vector2.up : Vector2.down);
        }
    }


    private void FixedUpdate()
    {
        if (!IsSpawned || !IsServer) return;
        if (!vidaTanque.EstaVivo)
        {
            direccionServidor = Direccion.Quieto;
            tanque.Detener();
            return;
        }
        if (partida.Terminada || direccionServidor == Direccion.Quieto)
        {
            tanque.Detener();
            return;
        }

        comandos[(int)direccionServidor]?.Execute();
    }
}
