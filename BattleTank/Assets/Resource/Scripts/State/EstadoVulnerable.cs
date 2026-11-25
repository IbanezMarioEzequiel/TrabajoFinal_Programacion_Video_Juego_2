using UnityEngine;

public class EstadoVulnerable : IEstadoVidaTanque
{
    public void RecibirImpacto(VidaTanque tanque)
    {
        tanque.PerderUnPuntoDeVida();
    }
}
