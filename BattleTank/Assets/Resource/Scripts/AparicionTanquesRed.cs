using Unity.Netcode;
using UnityEngine;

public class AparicionTanquesRed : MonoBehaviour
{
    [SerializeField] private Transform spawnAzul;
    [SerializeField] private Transform spawnRojo;

    public Transform ObtenerPunto(ulong propietario)
    {
        return propietario == NetworkManager.ServerClientId
            ? spawnAzul
            : spawnRojo;
    }
}