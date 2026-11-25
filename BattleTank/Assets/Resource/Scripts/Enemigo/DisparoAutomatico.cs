using UnityEngine;

[RequireComponent(typeof(Disparo))]
public class DisparoAutomatico : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float intervalo = 2f;
    [SerializeField] private BaseProtegida baseProtegida;

    private Disparo disparo;
    private float tiempoRestante;

    private void Awake()
    {
        disparo = GetComponent<Disparo>();
    }

    private void OnEnable()
    {
        tiempoRestante = intervalo;
        baseProtegida.Destruida += DetenerDisparo;
    }

    private void OnDisable()
    {
        baseProtegida.Destruida -= DetenerDisparo;
    }

    private void Update()
    {
        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            disparo.Disparar();
            tiempoRestante = intervalo;
        }
    }

    private void DetenerDisparo()
    {
        enabled = false;
    }
}