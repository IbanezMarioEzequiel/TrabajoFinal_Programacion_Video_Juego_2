using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class VidaTanqueRed : NetworkBehaviour, IImpactable
{
    [SerializeField] private SpriteRenderer dibujo;

    public event System.Action DestruidoEnServidor;

    public bool EstaVivo => vida.Value > 0;

    private const int VidaMaxima = 2;

    private NetworkVariable<int> vida = new NetworkVariable<int>(
        VidaMaxima,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private BoxCollider2D colision;
    private PartidaRed partida;
    private bool esAzul;

    private void Awake()
    {
        colision = GetComponent<BoxCollider2D>();
    }

    public override void OnNetworkSpawn()
    {
        esAzul = OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId;
        gameObject.layer = LayerMask.NameToLayer(esAzul ? "TanquePlayer" : "TanqueEnemigo");

        if (IsServer)
            partida = FindFirstObjectByType<PartidaRed>();

        vida.OnValueChanged += AlCambiarVida;
        MostrarVida(vida.Value);
    }

    public override void OnNetworkDespawn()
    {
        vida.OnValueChanged -= AlCambiarVida;
    }

    public void RecibirImpacto()
    {
        if (!IsSpawned || !IsServer) return;
        if (!EstaVivo || partida.Terminada) return;

        vida.Value--;

        if (!EstaVivo)
        {
            DestruidoEnServidor?.Invoke();
        }
    }

    public void RestaurarVida()
    {
        if (!IsSpawned || !IsServer || partida.Terminada) return;

        vida.Value = VidaMaxima;
    }

    private void AlCambiarVida(int anterior, int actual)
    {
        MostrarVida(actual);
        if(actual<anterior) AudioTactico.Emitir(actual==0?SonidoBT.Explosion:SonidoBT.Impacto);
    }

    private void MostrarVida(int actual)
    {
        dibujo.enabled = actual > 0;
        colision.enabled = actual > 0;

        Color colorEquipo = esAzul ? Color.cyan : Color.red;
        dibujo.color = actual == 1 ? Color.Lerp(colorEquipo, Color.white, 0.6f) : colorEquipo;
    }
}
