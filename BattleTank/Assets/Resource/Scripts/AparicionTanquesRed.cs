using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkManager))]
public class AparicionTanquesRed : MonoBehaviour
{
    [SerializeField] private Transform spawnAzul;
    [SerializeField] private Transform spawnRojo;

    private NetworkManager gestor;

    private void Awake()
    {
        gestor = GetComponent<NetworkManager>();
        gestor.ConnectionApprovalCallback = AprobarConexion;
    }

    private void AprobarConexion(
        NetworkManager.ConnectionApprovalRequest solicitud,
        NetworkManager.ConnectionApprovalResponse respuesta)
    {
        bool esHost = solicitud.ClientNetworkId == NetworkManager.ServerClientId;
        Transform punto = ObtenerPunto(solicitud.ClientNetworkId);

        Debug.Log($"Conexión recibida. Cliente: {solicitud.ClientNetworkId}, punto: {punto}");

        if (punto == null)
        {
            respuesta.Approved = false;
            respuesta.Reason = esHost ? "Falta asignar SpawnAzul" : "Falta asignar SpawnRojo";
            respuesta.Pending = false;
            Debug.LogError(respuesta.Reason);
            return;
        }

        respuesta.Approved = true;
        respuesta.CreatePlayerObject = true;
        respuesta.Position = punto.position;
        respuesta.Rotation = Quaternion.identity;
        respuesta.Pending = false;
    }
    public Transform ObtenerPunto(ulong propietario)
    {
        return propietario == NetworkManager.ServerClientId ? spawnAzul : spawnRojo;
    }
}