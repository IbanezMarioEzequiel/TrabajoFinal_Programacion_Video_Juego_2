using UnityEngine;

public class ApuntarABase : IEstrategiaApuntado
{
    private readonly Vector2 posicionBase;

    public ApuntarABase(Vector2 posicionBase)
    {
        this.posicionBase = posicionBase;
    }

    public Vector2 ElegirObjetivo()
    {
        return posicionBase;
    }
}
