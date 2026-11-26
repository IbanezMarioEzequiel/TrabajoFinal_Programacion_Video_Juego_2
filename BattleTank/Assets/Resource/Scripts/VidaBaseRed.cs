using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
public class VidaBaseRed : NetworkBehaviour ,IImpactable
{
    private NetworkVariable<int> vida = new NetworkVariable<int>(
        3,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public int Resistencia => vida.Value;
    private bool Azul => gameObject.layer==LayerMask.NameToLayer("BasePlayer");
    private SpriteRenderer dibujo;
    private BoxCollider2D colision;
    [SerializeField] private PartidaRed partida;

    public event System.Action DestruidaEnServidor;

    private void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
        colision = GetComponent<BoxCollider2D>();
    }

    public override void OnNetworkSpawn()
    {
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
        if (vida.Value <= 0 || partida.Terminada) return;

        vida.Value--;

        if (vida.Value == 0)
        {
            DestruidaEnServidor?.Invoke();
        }
    }

    private void AlCambiarVida(int anterior, int actual)
    {
        MostrarVida(actual);
        AudioTactico.Emitir(actual==0?SonidoBT.Explosion:SonidoBT.Impacto);
        Debug.Log($"Base: {actual} de 3 puntos de vida.", this);
    }

    private void MostrarVida(int actual)
    {
        dibujo.enabled = actual > 0;
        colision.enabled = actual > 0;

        Color equipo=Azul?Color.cyan:new Color(1,.28f,.22f);
        dibujo.color=Color.Lerp(Color.white,equipo,.4f+.2f*actual);
    }
}
