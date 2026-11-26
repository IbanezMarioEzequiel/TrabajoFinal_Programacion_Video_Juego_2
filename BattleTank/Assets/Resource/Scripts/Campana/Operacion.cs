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
    [SerializeField] BaseCampana baseAzul;
    public BaseCampana Base => baseAzul;
    public MuroCampana Muro {get; private set;}
    public BotinesDeFase Botines {get;} = new BotinesDeFase();
    readonly ModuloDeDano[] fichas = new ModuloDeDano[2];
    public bool EnCombate => !Detenida && !Botines.EnRecogida;
    float avanzarDesde;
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
        baseAzul.Preparar(this);
        Muro=MuroCampana.Rodear(baseAzul,this);
        Mapa=new MapaTactico(filas);
        CapaPared=LayerMask.GetMask("Pared");
        ContraAliados=CapaPared | LayerMask.GetMask("Player","BasePlayer");
        ContraEnemigos=CapaPared | LayerMask.GetMask("Enemigo","BasePlayer");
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
        if(Red.Invitado || Red.Esperando) return;
        if(Botines.EnRecogida)
        {
            if(!Detenida) RecogerBotines();
            else if(victoria && etapa<2 && Time.time>=avanzarDesde)
            {
                avanzarDesde=Time.time+1;
                Continuar();
            }
            return;
        }
        if (Detenida || Time.time<siguiente || creados>=Objetivo || enemigos.Count>=(etapa==2?4:3)) return;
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
        if(++eliminados==Objetivo) SoltarBotines(tanque.Posicion);
    }
    void SoltarBotines(Vector2 origen)
    {
        bool dos=aliados.Count==2;
        Vector2 uno=CeldaParaBotin(origen,Vector2.negativeInfinity);
        Vector2 otro=dos?CeldaParaBotin(origen,uno):Vector2.zero;
        Botines.Soltar(dos,uno,otro);
        MostrarBotines();
    }
    Vector2 CeldaParaBotin(Vector2 origen,Vector2 ocupada)
    {
        // Busca suelo libre cerca de la última baja y fuera del tanque, para que recoger sea una acción.
        float mejor=float.PositiveInfinity;
        Vector2 resultado=origen;
        for(int y=1;y<Mapa.Alto-1;y++) for(int x=1;x<Mapa.Ancho-1;x++)
        {
            var p=new Vector2(x,y);
            if(!Mapa.Cabe(p) || (p-ocupada).sqrMagnitude<2 || (AliadoCercano(p).Posicion-p).sqrMagnitude<1.2f) continue;
            float distancia=(p-origen).sqrMagnitude;
            if(distancia>=mejor) continue;
            mejor=distancia; resultado=p;
        }
        return resultado;
    }
    void MostrarBotines()
    {
        for(int i=0;i<fichas.Length;i++)
        {
            if(Botines.Falta(i+1))
            {
                if(!fichas[i]) fichas[i]=ModuloDeDano.Crear(transform,i+1,i==0?Botines.Punto1:Botines.Punto2);
            }
            else if(fichas[i]) { Destroy(fichas[i].gameObject); fichas[i]=null; }
        }
    }
    void RecogerBotines()
    {
        foreach(var aliado in aliados)
        {
            if(!Botines.Recoger(aliado.Id,aliado.Posicion)) continue;
            SesionCampana.Mejorar(aliado.Id);
            Sonar(SonidoBT.MejoraDano);
            MostrarBotines();
        }
        if(Botines.TodosRecogidos) Finalizar(true);
    }
    public void Finalizar(bool ganada)
    {
        if(Detenida || (ganada && !Botines.TodosRecogidos)) return;
        avanzarDesde=Time.time+1.15f;
        if(!ganada) Sonar(SonidoBT.Derrota);
        else Invoke(nameof(SonarVictoria),.45f);
        victoria=ganada;
        Detenida=true;
        // El HUD comparte este objeto con el pool y continúa activo tras la última baja.
    }
    void SonarVictoria() => Sonar(SonidoBT.Victoria);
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
    public void Disparar(Vector2 p, Quaternion giro, bool aliado,bool triple,int dano)
    {
        MostrarDisparo(p,giro,aliado,triple,dano);
        if(Red.IsSpawned && Red.IsServer) Red.DisparoRpc(p,giro,aliado,triple);
    }
    public void MostrarDisparo(Vector2 p,Quaternion giro,bool aliado,bool triple,int dano=1)
    {
        var capas=aliado?ContraEnemigos:ContraAliados;
        Balas.DispararDesde(p,giro,capas,dano);
        if(triple)
        {
            Balas.DispararDesde(p,giro*Quaternion.Euler(0,0,14),capas,dano);
            Balas.DispararDesde(p,giro*Quaternion.Euler(0,0,-14),capas,dano);
        }
        AudioTactico.Tocar(true);
    }
    // Las réplicas conservan su identidad entre paquetes; las balas del invitado son visuales.
    public void Replicar(EnlaceCampana.Pose[] poses,int cantidad,int vidas,int bajas,int restantes,bool detenida,bool ganada,bool premio,EnlaceCampana.Sector sector)
    {
        SesionCampana.Replicar(vidas,bajas);
        SesionCampana.ReplicarDano(sector.dano1,sector.dano2);
        if(Muro.Salud!=sector.muroHp) Muro.Mostrar(sector.muroHp);
        if(Base.Salud!=sector.baseHp) Base.Mostrar(sector.baseHp);
        Botines.Aplicar(sector.emitidos,sector.pendientes,sector.uno,sector.dos);
        MostrarBotines();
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
        if(!Detenida || (victoria && !Botines.TodosRecogidos)) return;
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
