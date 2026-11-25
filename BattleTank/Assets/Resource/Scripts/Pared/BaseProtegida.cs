using System;
using UnityEngine;


public class BaseProtegida : MonoBehaviour , IImpactable
{
    [SerializeField, Min(1)] private int vidaInicial = 3;

    public event Action Destruida;

    private int vidaActual;

    private void Awake()
    {
        vidaActual = vidaInicial;
    }

    public void RecibirImpacto()
    {
        if (vidaActual <= 0) return;

        vidaActual--;
        Debug.Log($"Vida de la base: {vidaActual}", this);

        if (vidaActual == 0)
        {
            Destruida?.Invoke();
            gameObject.SetActive(false);
        }
    }

}
