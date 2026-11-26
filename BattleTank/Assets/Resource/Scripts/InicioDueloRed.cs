using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NetworkManager))]
public class InicioDueloRed : MonoBehaviour
{
    [SerializeField] private string escenaArena = "PruevaRed";
    [SerializeField] private NetworkObject prefabTanque;

    private NetworkManager gestor;
    private bool iniciarCarga;
    private bool duelo;
    public static bool AmbosListos { get; private set; }
    public void Configurar(bool esDuelo)
    {
        duelo=esDuelo;
        AmbosListos=false;
        gestor.NetworkConfig.ConnectionData=new byte[]{(byte)(duelo?2:1)};
    }

    private void Awake()
    {
        gestor = GetComponent<NetworkManager>();

        gestor.ConnectionApprovalCallback = AprobarConexion;
        gestor.OnServerStarted += AlIniciarServidor;
        gestor.OnClientConnectedCallback += AlConectarJugador;
    }

    private void AprobarConexion(
        NetworkManager.ConnectionApprovalRequest solicitud,
        NetworkManager.ConnectionApprovalResponse respuesta)
    {
        bool anfitrion = solicitud.ClientNetworkId == NetworkManager.ServerClientId;
        bool mismoModo = solicitud.Payload != null && solicitud.Payload.Length == 1 &&
            solicitud.Payload[0] == (duelo ? 2 : 1);
        respuesta.Approved = anfitrion || (mismoModo && gestor.ConnectedClientsIds.Count < 2);
        if(!respuesta.Approved) respuesta.Reason = "El código es de otro modo o la sala está completa.";

        // El tanque se crea cuando la arena ya está cargada.
        respuesta.CreatePlayerObject = false;
        respuesta.Pending = false;
    }

    private void AlIniciarServidor()
    {
        gestor.SceneManager.OnLoadEventCompleted += AlTerminarCarga;
    }

    private void AlConectarJugador(ulong clienteId)
    {
        if (!gestor.IsServer) return;
        if (clienteId == NetworkManager.ServerClientId) return;

        iniciarCarga = true;
    }

    private void Update()
    {
        if (!iniciarCarga) return;
        iniciarCarga = false;

        if (!gestor.IsServer || gestor.ConnectedClientsIds.Count != 2) return;
        if (SceneManager.GetActiveScene().name == escenaArena) return;

        if(!duelo) SesionCampana.Reiniciar(true);
        var estado = gestor.SceneManager.LoadScene(
            duelo ? escenaArena : SesionCampana.Escenas[0],
            LoadSceneMode.Single
        );

        if (estado != SceneEventProgressStatus.Started)
            Debug.LogError($"No se pudo cargar {escenaArena}: {estado}");
    }

    private void AlTerminarCarga(
        string nombreEscena,
        LoadSceneMode modo,
        List<ulong> clientesListos,
        List<ulong> clientesConTimeout)
    {
        if (!gestor.IsServer) return;
        if (clientesConTimeout.Count>0 || clientesListos.Count!=2)
        {
            GetComponent<MenuSala>().Salir();
            return;
        }
        if (System.Array.IndexOf(SesionCampana.Escenas,nombreEscena)>=0)
        {
            AmbosListos=true;
            return;
        }
        if(nombreEscena!=escenaArena) return;


        var puntos = FindFirstObjectByType<AparicionTanquesRed>();

        if (puntos == null || prefabTanque == null)
        {
            Debug.LogError("Revisá PuntosArena en la arena y Prefab Tanque en el menú.");
            return;
        }

        foreach (ulong clienteId in clientesListos)
        {
            if (!gestor.ConnectedClients.TryGetValue(clienteId, out var cliente))
                continue;

            if (cliente.PlayerObject != null) continue;

            Transform punto = puntos.ObtenerPunto(clienteId);
            NetworkObject tanque = Instantiate(
                prefabTanque, punto.position, Quaternion.identity
            );

            tanque.SpawnAsPlayerObject(clienteId, destroyWithScene: true);
        }
    }

    public static void PrepararCarga() => AmbosListos=false;
    private void OnDestroy()
    {
        if (gestor == null) return;

        gestor.OnServerStarted -= AlIniciarServidor;
        gestor.OnClientConnectedCallback -= AlConectarJugador;

        if (gestor.SceneManager != null)
            gestor.SceneManager.OnLoadEventCompleted -= AlTerminarCarga;
    }
}
