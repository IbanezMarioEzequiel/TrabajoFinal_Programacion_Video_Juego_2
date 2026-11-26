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

        Orientar(direccion);

        Vector2 desplazamiento = direccion * velocidad * Time.fixedDeltaTime;
        cuerpo.MovePosition(cuerpo.position + desplazamiento);
    }
    public void Orientar(Vector2 direccion)
    {
        DireccionActual = direccion;
        visual.up = direccion;
    }
    public void Detener()
    {
        cuerpo.linearVelocity = Vector2.zero;
    }
}
