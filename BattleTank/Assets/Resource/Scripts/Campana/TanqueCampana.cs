using UnityEngine;

/// <summary>Usa el mismo movimiento y daño para ambos jugadores, los enemigos y el jefe.</summary>
[DefaultExecutionOrder(-30)]
public sealed class TanqueCampana : MonoBehaviour, IImpactoConDano
{
    Operacion partida;
    SpriteRenderer visual;
    Blindaje clase;
    int mando, resistencia;
    float velocidad, intervalo, listo, protegido;
    Vector2 frente=Vector2.up, destino, origen;
    public int Id {get; set;}
    Vector2 posicionRed;
    public EnlaceCampana.Pose Capturar() => new EnlaceCampana.Pose {id=Id,mando=mando,clase=clase,
        posicion=Posicion,frente=frente,salud=Salud};
    public void RecibirPose(EnlaceCampana.Pose pose)
    {
        posicionRed=pose.posicion; Salud=pose.salud; Apuntar(pose.frente);
        if((Posicion-posicionRed).sqrMagnitude>2.25f) transform.position=posicionRed;
    }
    public int Salud { get; private set; }
    public bool EsJefe => clase==Blindaje.Jefe;
    public Vector2 Posicion => transform.position;
    public void Configurar(Operacion arena, SpriteRenderer sprite, Blindaje tipo, int control, int salud, float rapidez, float espera)
    {
        partida=arena; visual=sprite; clase=tipo; mando=control;
        Salud=resistencia=salud; velocidad=rapidez; intervalo=espera;
        origen=destino=posicionRed=Posicion;
        listo=Time.time+.6f;
    }
    void Update()
    {
        if(partida.Red.Invitado)
        {
            transform.position=Vector2.Lerp(Posicion,posicionRed,1-Mathf.Exp(-25*Time.deltaTime));
            return;
        }
        if (partida.Detenida || partida.Red.Esperando) return;
        if (mando==0) ConducirIA(); else ConducirJugador();
    }
    void ConducirJugador()
    {
        bool primero=mando==1;
        float x=Eje(primero?KeyCode.D:KeyCode.RightArrow, primero?KeyCode.A:KeyCode.LeftArrow);
        float y=Eje(primero?KeyCode.W:KeyCode.UpArrow, primero?KeyCode.S:KeyCode.DownArrow);
        bool remoto=mando==2 && partida.Red.EnLinea;
        var direccion=remoto ? partida.Red.Direccion : new Vector2(x,y).normalized;
        if (direccion!=Vector2.zero)
        {
            Vector2 paso=direccion*velocidad*partida.Mapa.FactorMovimiento(Posicion)*Mathf.Min(Time.deltaTime,.05f);
            Vector2 p=Posicion;
            if (partida.Mapa.Cabe(p+new Vector2(paso.x,0))) p.x+=paso.x;
            if (partida.Mapa.Cabe(p+new Vector2(0,paso.y))) p.y+=paso.y;
            transform.position=p;
            Apuntar(direccion);
        }
        if (remoto ? partida.Red.Gatillo : Input.GetKey(primero?KeyCode.Space:KeyCode.Return)) Disparar();
        visual.enabled=Time.time>=protegido || Mathf.FloorToInt(Time.time*12)%2==0;
    }
    static int Eje(KeyCode positivo, KeyCode negativo) =>
        (Input.GetKey(positivo)?1:0)-(Input.GetKey(negativo)?1:0);
    void ConducirIA()
    {
        Vector2 p=Posicion;
        Vector2 jugador=partida.AliadoCercano(p).Posicion;
        Vector2 baseAzul=partida.Base.Posicion;
        // Los asaltantes marchan hacia la base. Un defensor cercano puede interceptarlos.
        bool asaltante=Id%2==1 || EsJefe;
        bool interceptado=(jugador-p).sqrMagnitude<5f && !Physics2D.Linecast(p,jugador,partida.CapaPared);
        Vector2 blanco=asaltante && !interceptado ? baseAzul : jugador;
        Vector2 delta=blanco-p;
        bool visible=delta.sqrMagnitude<44 && !Physics2D.Linecast(p,blanco,partida.CapaPared);
        if (visible)
        {
            if(delta.sqrMagnitude>.001f) Apuntar(delta.normalized);
            Disparar();
            if(delta.sqrMagnitude<15) return;
        }
        if ((destino-p).sqrMagnitude<.0001f)
            destino=partida.Mapa.Proximo(Vector2Int.RoundToInt(p),Vector2Int.RoundToInt(blanco));
        if(!visible && destino!=p) Apuntar((destino-p).normalized);
        transform.position=Vector2.MoveTowards(p,destino,velocidad*partida.Mapa.FactorMovimiento(Posicion)*Time.deltaTime);
    }
    void Apuntar(Vector2 direccion) { frente=direccion; visual.transform.up=direccion; }
    void Disparar()
    {
        if (!partida.EnCombate || Time.time<listo) return;
        listo=Time.time+intervalo;
        Quaternion giro=Quaternion.FromToRotation(Vector3.up,frente);
        partida.Disparar(Posicion,giro,mando!=0,EsJefe,mando==0?1:SesionCampana.Dano(mando));
    }
    public void RecibirImpacto() => RecibirImpacto(1);
    public void RecibirImpacto(int dano)
    {
        if (partida.Red.Invitado || !partida.EnCombate || Salud<=0 || Time.time<protegido) return;
        Salud=Mathf.Max(0,Salud-dano);
        partida.Sonar(Salud>0?SonidoBT.Impacto:SonidoBT.Explosion);
        if (Salud>0) return;
        if (mando==0)
        {
            gameObject.SetActive(false);
            partida.EnemigoDerrotado(this);
            Destroy(gameObject);
            return;
        }
        SesionCampana.PerderVida();
        if (SesionCampana.Vidas==0) { partida.Finalizar(false); return; }
        Salud=resistencia;
        transform.position=origen;
        protegido=Time.time+2;
    }
}
