using Unity.Netcode;
using UnityEngine;

/// <summary>El anfitrión simula el combate. El invitado envía mandos y dibuja las poses recibidas.</summary>
public sealed class EnlaceCampana : NetworkBehaviour
{
    public struct Pose : INetworkSerializeByMemcpy
    {
        public int id, salud, mando;
        public Blindaje clase;
        public Vector2 posicion, frente;
    }

    Operacion juego;
    float proximaEntrada, proximoEstado, vencimiento;
    uint secuenciaEntrada, ultimaEntrada, secuenciaEstado, ultimoEstado;
    bool recibioEntrada;
    byte teclas;
    readonly Pose[] buffer = new Pose[6]; // dos aliados y hasta cuatro enemigos
    public bool EnLinea => Unity.Netcode.NetworkManager.Singleton && Unity.Netcode.NetworkManager.Singleton.IsListening;
    public bool Invitado => EnLinea && !Unity.Netcode.NetworkManager.Singleton.IsServer;
    public bool Esperando => EnLinea && (!IsSpawned || (IsServer && (!InicioDueloRed.AmbosListos || !recibioEntrada)));
    public Vector2 Direccion => Time.unscaledTime<vencimiento ? Decodificar(teclas) : Vector2.zero;
    public bool Gatillo => Time.unscaledTime<vencimiento && (teclas & 16)!=0;
    void Awake() => juego=GetComponent<Operacion>();
    static Vector2 Decodificar(byte t) => new Vector2(((t&1)!=0?1:0)-((t&2)!=0?1:0),
        ((t&4)!=0?1:0)-((t&8)!=0?1:0)).normalized;
    void LateUpdate()
    {
        if(!IsSpawned || !juego.Preparada) return;
        if(!IsServer)
        {
            if(Time.unscaledTime<proximaEntrada) return;
            proximaEntrada=Time.unscaledTime+1f/30;
            byte t=0;
            if(Input.GetKey(KeyCode.D)) t|=1;
            if(Input.GetKey(KeyCode.A)) t|=2;
            if(Input.GetKey(KeyCode.W)) t|=4;
            if(Input.GetKey(KeyCode.S)) t|=8;
            if(Input.GetKey(KeyCode.Space)) t|=16;
            MandosRpc(++secuenciaEntrada,t);
            return;
        }
        if(Esperando || Time.unscaledTime<proximoEstado) return;
        proximoEstado=Time.unscaledTime+.05f;
        int cantidad=0;
        foreach(var aliado in juego.ListaAliados) buffer[cantidad++]=aliado.Capturar();
        foreach(var enemigo in juego.ListaEnemigos) buffer[cantidad++]=enemigo.Capturar();
        EstadoRpc(++secuenciaEstado,buffer,cantidad,SesionCampana.Vidas,SesionCampana.Bajas,juego.Restantes,
            juego.Detenida,juego.Victoria,juego.RecompensaVisible);
    }
    [Rpc(SendTo.Server,InvokePermission=RpcInvokePermission.Everyone,Delivery=RpcDelivery.Unreliable)]
    void MandosRpc(uint secuencia,byte t,RpcParams rpc=default)
    {
        if(rpc.Receive.SenderClientId==Unity.Netcode.NetworkManager.ServerClientId || secuencia<=ultimaEntrada) return;
        ultimaEntrada=secuencia; teclas=t; vencimiento=Time.unscaledTime+.35f; recibioEntrada=true;
    }
    [Rpc(SendTo.NotServer,InvokePermission=RpcInvokePermission.Server,Delivery=RpcDelivery.Unreliable)]
    void EstadoRpc(uint secuencia,Pose[] poses,int cantidad,int vidas,int bajas,int restantes,
        bool detenida,bool victoria,bool premio)
    {
        if(!juego.Preparada || secuencia<=ultimoEstado) return;
        ultimoEstado=secuencia;
        juego.Replicar(poses,cantidad,vidas,bajas,restantes,detenida,victoria,premio);
    }
    [Rpc(SendTo.NotServer,InvokePermission=RpcInvokePermission.Server)]
    public void DisparoRpc(Vector2 posicion,Quaternion giro,bool aliado,bool triple)
    {
        if(juego.Preparada) juego.MostrarDisparo(posicion,giro,aliado,triple);
    }
    [Rpc(SendTo.NotServer,InvokePermission=RpcInvokePermission.Server)]
    public void SonidoRpc(SonidoBT sonido) => AudioTactico.Emitir(sonido);
    public void CambiarEscena(string nombre)
    {
        if(!IsServer || !InicioDueloRed.AmbosListos) return;
        var estado=NetworkManager.SceneManager.LoadScene(nombre,UnityEngine.SceneManagement.LoadSceneMode.Single);
        if(estado==SceneEventProgressStatus.Started) InicioDueloRed.PrepararCarga();
        else Debug.LogWarning("La carga no pudo comenzar: "+estado);
    }
}
