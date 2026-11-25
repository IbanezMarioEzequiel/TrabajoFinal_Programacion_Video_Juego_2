using UnityEngine;

public class Bala : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float velocidad = 8f;
    [SerializeField, Min(0.1f)] private float duracion = 1f;

    [SerializeField] private LayerMask capaParedes;

    private float tiempoRestante;

    public void Lanzar(Transform puntoDisparo)
    {
        // Copia la posición y orientación del cañón en el instante del disparo.
        transform.SetPositionAndRotation(puntoDisparo.position, puntoDisparo.rotation);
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
            transform.position, direccion, distancia, capaParedes
        );

        if (impacto.collider != null)
        {
            if (impacto.collider.TryGetComponent<IImpactable>(out var objetivo))
            {
                objetivo.RecibirImpacto();
            }

            gameObject.SetActive(false);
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
