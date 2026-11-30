using UnityEngine;

public interface IImpactable 
{
    void RecibirImpacto();
}

// Un proyectil mejorado entrega el daño en un único impacto.
public interface IImpactoConDano : IImpactable
{
    void RecibirImpacto(int dano);
}
