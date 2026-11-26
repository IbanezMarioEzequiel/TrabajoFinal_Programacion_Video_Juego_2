using UnityEngine;

/// <summary>La base usa el sprite y el collider de BaseAzul. El anfitrión valida los impactos.</summary>
[RequireComponent(typeof(SpriteRenderer),typeof(BoxCollider2D))]
public sealed class BaseCampana : MonoBehaviour, IImpactable
{
    public const int Blindaje = 3;
    public int Salud { get; private set; } = Blindaje;
    public Vector2 Posicion => transform.position;
    Operacion partida;
    SpriteRenderer dibujo;
    BoxCollider2D caja;

    public void Preparar(Operacion operacion)
    {
        partida=operacion;
        dibujo=GetComponent<SpriteRenderer>();
        caja=GetComponent<BoxCollider2D>();
        Mostrar(Blindaje);
    }
    public void Mostrar(int salud)
    {
        Salud=salud;
        dibujo.enabled=caja.enabled=salud>0;
        dibujo.color=Color.Lerp(Color.white,Color.cyan,.4f+.2f*salud);
    }
    public void RecibirImpacto()
    {
        if(!partida || partida.Red.Invitado || !partida.EnCombate || Salud==0) return;
        Mostrar(Salud-1);
        partida.Sonar(Salud==0?SonidoBT.Explosion:SonidoBT.Impacto);
        if(Salud==0) partida.Finalizar(false);
    }
}
