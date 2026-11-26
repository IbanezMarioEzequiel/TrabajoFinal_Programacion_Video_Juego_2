using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Coordina las oleadas, las vidas compartidas y el avance entre escenas.</summary>
public sealed class Operacion : MonoBehaviour
{
    [SerializeField] int etapa;
    [SerializeField] string titulo;
    [SerializeField] string[] filas;
    [SerializeField] Color terreno;
    [SerializeField] Sprite spriteTanque;
    [SerializeField] PoolBalas balas;
    readonly List<Vector2> entradas=new List<Vector2>();
    readonly List<TanqueCampana> enemigos=new List<TanqueCampana>();
    readonly List<TanqueCampana> aliados=new List<TanqueCampana>(2);
    public EnlaceCampana Red {get; private set;}
    public bool Preparada {get; private set;}
    public List<TanqueCampana> ListaAliados => aliados;
    public List<TanqueCampana> ListaEnemigos => enemigos;
    Camera camara;
    int creados, eliminados, turnoEntrada;
    int Objetivo => 5 + etapa*2 + (etapa==2 ? 1 : 0);
    float siguiente, avisoHasta;
    bool victoria;
    TanqueCampana jefe;
    public Sprite SpriteTanque => spriteTanque;
    public PoolBalas Balas => balas;
    public MapaTactico Mapa {get; private set;}
    public int CapaPared {get; private set;}
    public int ContraAliados {get; private set;}
    public int ContraEnemigos {get; private set;}
    public bool Detenida {get; private set;}
    public string Titulo => titulo;
    public int Etapa => etapa;
    public int Restantes => Objetivo-eliminados;
    public bool RecompensaVisible => Time.time<avisoHasta;
    public bool Victoria => victoria;
    public TanqueCampana Jefe => jefe;
    public IReadOnlyList<TanqueCampana> Aliados => aliados;
    void Start()
    {
        Red=GetComponent<EnlaceCampana>();
        Mapa=new MapaTactico(filas);
        CapaPared=LayerMask.GetMask("Pared");
        ContraAliados=CapaPared | LayerMask.GetMask("Player");
        ContraEnemigos=CapaPared | LayerMask.GetMask("Enemigo");
        camara=Camera.main;
        camara.transform.position=new Vector3((Mapa.Ancho-1)*.5f,(Mapa.Alto-1)*.5f,-10);
        camara.backgroundColor=PanelTactico.Fondo;
        camara.clearFlags=CameraClearFlags.SolidColor;
        gameObject.AddComponent<TerrenoTactico>().Construir(Mapa,terreno,etapa);
        for(int y=0;y<Mapa.Alto;y++) for(int x=0;x<Mapa.Ancho;x++)
        {
            char marca=Mapa.Celda(x,y);
            var p=new Vector2(x,y);
            if(marca=='E') entradas.Add(p);
            if(!Red.Invitado && (marca=='1' || (marca=='2' && (Red.EnLinea || SesionCampana.Cooperativo))))
            {
                var aliado=FabricaBlindados.Crear(this,p,Blindaje.Aliado,marca-'0');
                aliado.Id=marca-'0';
                aliados.Add(aliado);
            }
        }
        gameObject.AddComponent<PanelCampana>().Preparar(this);
        Preparada=true;
        siguiente=Time.time+.8f;
    }
    void Update()
    {
        camara.orthographicSize=Mathf.Max(Mapa.Alto*.5f+.9f,(Mapa.Ancho*.5f+.4f)/camara.aspect);
        if (Red.Invitado || Red.Esperando || Detenida || Time.time<siguiente || creados>=Objetivo || enemigos.Count>=(etapa==2?4:3)) return;
        bool esJefe=etapa==2 && creados==Objetivo-1;
        if (esJefe && enemigos.Count>0) return;
        var p=entradas[turnoEntrada++%entradas.Count];
        siguiente=Time.time+.35f;
        foreach(var otro in enemigos) if((otro.Posicion-p).sqrMagnitude<1) return;
        if((AliadoCercano(p).Posicion-p).sqrMagnitude<1) return;
        var clase=esJefe ? Blindaje.Jefe : (creados+etapa)%3==2 ? Blindaje.Acorazado : Blindaje.Explorador;
        var nuevo=FabricaBlindados.Crear(this,p,clase,0);
        nuevo.Id=3+creados;
        enemigos.Add(nuevo);
        if(esJefe) { jefe=nuevo; Sonar(SonidoBT.Alarma); }
        creados++; siguiente=Time.time+1.5f;
    }
    public TanqueCampana AliadoCercano(Vector2 p)
    {
        if(aliados.Count==1) return aliados[0];
        return (aliados[0].Posicion-p).sqrMagnitude<(aliados[1].Posicion-p).sqrMagnitude ? aliados[0] : aliados[1];
    }
    public void EnemigoDerrotado(TanqueCampana tanque)
    {
        enemigos.Remove(tanque);
        if(SesionCampana.RegistrarBaja()) { avisoHasta=Time.time+2.3f; Sonar(SonidoBT.VidaExtra); }
        if(++eliminados==Objetivo) Finalizar(true);
    }
    public void Finalizar(bool ganada)
    {
        Sonar(ganada?SonidoBT.Victoria:SonidoBT.Derrota);
        victoria=ganada;
        Detenida=true;
        // El HUD comparte este objeto con el pool y continúa activo tras la última baja.
    }
    public void Salir()
    {
        if(Red.EnLinea) FindFirstObjectByType<MenuSala>()?.Salir();
        else SceneManager.LoadScene("Menu");
    }
    public void Sonar(SonidoBT sonido)
    {
        AudioTactico.Emitir(sonido);
        if(Red.IsSpawned && Red.IsServer) Red.SonidoRpc(sonido);
    }
    public void Disparar(Vector2 p, Quaternion giro, bool aliado,bool triple)
    {
        MostrarDisparo(p,giro,aliado,triple);
        if(Red.IsSpawned && Red.IsServer) Red.DisparoRpc(p,giro,aliado,triple);
    }
    public void MostrarDisparo(Vector2 p,Quaternion giro,bool aliado,bool triple)
    {
        var capas=aliado?ContraEnemigos:ContraAliados;
        Balas.DispararDesde(p,giro,capas);
        if(triple)
        {
            Balas.DispararDesde(p,giro*Quaternion.Euler(0,0,14),capas);
            Balas.DispararDesde(p,giro*Quaternion.Euler(0,0,-14),capas);
        }
        AudioTactico.Tocar(true);
    }
    // Las réplicas conservan su identidad entre paquetes; las balas del invitado son visuales.
    public void Replicar(EnlaceCampana.Pose[] poses,int cantidad,int vidas,int bajas,int restantes,bool detenida,bool ganada,bool premio)
    {
        SesionCampana.Replicar(vidas,bajas);
        eliminados=Objetivo-restantes; Detenida=detenida; victoria=ganada;
        avisoHasta=premio?Time.time+.2f:0;
        for(int i=enemigos.Count-1;i>=0;i--)
        {
            bool presente=false;
            for(int j=0;j<cantidad;j++) if(poses[j].id==enemigos[i].Id) presente=true;
            if(!presente){ Destroy(enemigos[i].gameObject); enemigos.RemoveAt(i); }
        }
        for(int i=0;i<cantidad;i++)
        {
            var p=poses[i];
            var lista=p.mando==0?enemigos:aliados;
            TanqueCampana tanque=null;
            foreach(var existente in lista) if(existente.Id==p.id){ tanque=existente; break; }
            if(!tanque)
            {
                tanque=FabricaBlindados.Crear(this,p.posicion,p.clase,p.mando);
                tanque.Id=p.id; lista.Add(tanque);
                if(tanque.EsJefe) jefe=tanque;
            }
            tanque.RecibirPose(p);
        }
    }
    public void Continuar()
    {
        if(Red.EnLinea)
        {
            if(!Red.IsServer || !InicioDueloRed.AmbosListos) return;
            bool siguienteMapa=victoria && etapa<2;
            if(!siguienteMapa) SesionCampana.Reiniciar(true);
            Red.CambiarEscena(SesionCampana.Escenas[siguienteMapa?etapa+1:0]);
            return;
        }
        if(victoria && etapa<2) SceneManager.LoadScene(SesionCampana.Escenas[etapa+1]);
        else SesionCampana.Nueva(SesionCampana.Cooperativo);
    }
}
