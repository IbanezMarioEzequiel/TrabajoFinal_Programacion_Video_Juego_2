using UnityEngine;

public class Disparo : MonoBehaviour
{
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private PoolBalas poolBalas;

    public void Disparar()
    {
        poolBalas.DispararDesde(puntoDisparo);
    }
}
