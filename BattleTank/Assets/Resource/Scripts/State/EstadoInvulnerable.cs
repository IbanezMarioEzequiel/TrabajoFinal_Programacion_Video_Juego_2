using UnityEngine;

public class EstadoInvulnerable : IEstadoVidaTanque
{
    public void RecibirImpacto(VidaTanque tanque)
    {
        // La bala impacta y vuelve al pool. El tanque conserva su vida.
    }
}
