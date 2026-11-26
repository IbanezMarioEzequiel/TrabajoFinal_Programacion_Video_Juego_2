using UnityEngine;

public class Disparo : MonoBehaviour
{
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private PoolBalas poolBalas;
    [SerializeField] private LayerMask capasDeImpacto;


    public void Disparar()
    {
        poolBalas.DispararDesde(puntoDisparo, capasDeImpacto);
    }
}
