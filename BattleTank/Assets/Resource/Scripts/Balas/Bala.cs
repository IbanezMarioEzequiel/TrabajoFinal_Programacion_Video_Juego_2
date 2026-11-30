using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float velocidad = 8f;
    [SerializeField, Min(0.1f)] private float duracion = 1f;

    private LayerMask capasDeImpacto;

    private float tiempoRestante;
    private int potencia;

    public void Lanzar(Transform puntoDisparo, LayerMask capasDelDisparo)
    {
        Lanzar(puntoDisparo.position, puntoDisparo.rotation, capasDelDisparo);
    }

    public void Lanzar(Vector3 posicion, Quaternion rotacion, LayerMask capasDelDisparo, int dano=1)
    {
        potencia=dano;
        capasDeImpacto = capasDelDisparo;
        transform.SetPositionAndRotation(posicion, rotacion);
        tiempoRestante = duracion;
        gameObject.SetActive(true);
    }

    private void Update()
    {
        float paso = Mathf.Min(Time.deltaTime, tiempoRestante);
        float distancia = velocidad * paso;
        Vector2 direccion = transform.up;

        // Revisamos el tramo que la bala recorrería en este frame.
        RaycastHit2D impacto = Physics2D.Raycast(
            transform.position, direccion, distancia, capasDeImpacto
        );

        if (impacto.collider != null)
        {
            Collider2D colliderAlcanzado = impacto.collider;
            gameObject.SetActive(false);

            if (colliderAlcanzado.TryGetComponent<IImpactoConDano>(out var tanque))
                tanque.RecibirImpacto(potencia);
            else if (colliderAlcanzado.TryGetComponent<IImpactable>(out var objetivo))
            {
                objetivo.RecibirImpacto();
            }

            return;
        }

        transform.position += (Vector3)(direccion * distancia);
        tiempoRestante -= paso;

        if (tiempoRestante <= 0f)
        {
            gameObject.SetActive(false);
        }
    }
}
