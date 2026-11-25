using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform visual;

    public Vector2 DireccionActual { get; private set; } = Vector2.up;
    [SerializeField, Min(0f)] private float velocidad = 4f;

    private Rigidbody2D cuerpo;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
    }

    public void Mover(Vector2 direccion)
    {
        if (direccion == Vector2.zero) return;

        DireccionActual = direccion;

        // Alinea el eje superior del dibujo con la dirección de movimiento.
        visual.up = DireccionActual;

        Vector2 desplazamiento = direccion * velocidad * Time.fixedDeltaTime;
        cuerpo.MovePosition(cuerpo.position + desplazamiento);
    }
}
