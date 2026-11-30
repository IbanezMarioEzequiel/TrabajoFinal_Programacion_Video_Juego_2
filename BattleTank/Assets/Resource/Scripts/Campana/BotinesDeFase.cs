using UnityEngine;

/// <summary>La asignación es fija: el tanque J1 solamente puede consumir el módulo J1.</summary>
public sealed class BotinesDeFase
{
    public const float Radio=.55f;
    public Vector2 Punto1 {get; private set;}
    public Vector2 Punto2 {get; private set;}
    public int Emitidos {get; private set;}
    public int Pendientes {get; private set;}
    public bool EnRecogida => Emitidos!=0;
    public bool TodosRecogidos => EnRecogida && Pendientes==0;

    public void Soltar(bool dos,Vector2 uno,Vector2 dosPos)
    {
        if(EnRecogida) return;
        Aplicar(dos?3:1,dos?3:1,uno,dosPos);
    }
    public void Aplicar(int emitidos,int pendientes,Vector2 uno,Vector2 dos)
    {
        Emitidos=emitidos; Pendientes=pendientes; Punto1=uno; Punto2=dos;
    }
    public bool Falta(int id) => id>=1 && id<=2 && (Pendientes & (1<<(id-1)))!=0;
    public bool Recoger(int id,Vector2 tanque)
    {
        if(!Falta(id)) return false;
        Vector2 punto=id==1?Punto1:Punto2;
        if((tanque-punto).sqrMagnitude>Radio*Radio) return false;
        Pendientes &= ~(1<<(id-1));
        return true;
    }
}
