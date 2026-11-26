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
        Mapa=new MapaTactico(filas);
        CapaPared=LayerMask.GetMask("Pared");
        ContraAliados=CapaPared | LayerMask.GetMask("Player");
        ContraEnemigos=CapaPared | LayerMask.GetMask("Enemigo");
        camara=Camera.main;
        camara.transform.position=new Vector3((Mapa.Ancho-1)*.5f,(Mapa.Alto-1)*.5f,-10);
        camara.backgroundColor=PanelTactico.Fondo;
        camara.clearFlags=CameraClearFlags.SolidColor;
        gameObject.AddComponent<TerrenoTactico>().Construir(Mapa,terreno);
        for(int y=0;y<Mapa.Alto;y++) for(int x=0;x<Mapa.Ancho;x++)
        {
            char marca=Mapa.Celda(x,y);
            var p=new Vector2(x,y);
            if(marca=='E') entradas.Add(p);
            if(marca=='1' || (marca=='2' && SesionCampana.Cooperativo))
                aliados.Add(FabricaBlindados.Crear(this,p,Blindaje.Aliado,marca-'0'));
        }
        gameObject.AddComponent<PanelCampana>().Preparar(this);
        siguiente=Time.time+.8f;
    }
    void Update()
    {
        camara.orthographicSize=Mathf.Max(Mapa.Alto*.5f+.9f,(Mapa.Ancho*.5f+.4f)/camara.aspect);
        if (Detenida || Time.time<siguiente || creados>=Objetivo || enemigos.Count>=3) return;
        bool esJefe=etapa==2 && creados==Objetivo-1;
        if (esJefe && enemigos.Count>0) return;
        var p=entradas[turnoEntrada++%entradas.Count];
        siguiente=Time.time+.35f;
        foreach(var otro in enemigos) if((otro.Posicion-p).sqrMagnitude<1) return;
        if((AliadoCercano(p).Posicion-p).sqrMagnitude<1) return;
        var clase=esJefe ? Blindaje.Jefe : (creados+etapa)%3==2 ? Blindaje.Acorazado : Blindaje.Explorador;
        var nuevo=FabricaBlindados.Crear(this,p,clase,0);
        enemigos.Add(nuevo);
        if(esJefe) jefe=nuevo;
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
        if(SesionCampana.RegistrarBaja()) avisoHasta=Time.time+2.3f;
        if(++eliminados==Objetivo) Finalizar(true);
    }
    public void Finalizar(bool ganada)
    {
        victoria=ganada;
        Detenida=true;
        // El HUD comparte este objeto con el pool y continúa activo tras la última baja.
    }
    public void Continuar()
    {
        if(victoria && etapa<2) SceneManager.LoadScene(SesionCampana.Escenas[etapa+1]);
        else SesionCampana.Nueva(SesionCampana.Cooperativo);
    }
}
