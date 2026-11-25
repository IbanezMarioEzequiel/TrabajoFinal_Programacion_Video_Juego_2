using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private ICommand arriba;
    private ICommand abajo;
    private ICommand izquierda;
    private ICommand derecha;

    private ICommand ordenActual;

    private Disparo disparo;

    private void Awake()
    {
        PlayerMovement tanque = GetComponent<PlayerMovement>();

        // Creamos las cuatro órdenes una sola vez y las reutilizamos.
        arriba = new MoveCommand(tanque, Vector2.up);
        abajo = new MoveCommand(tanque, Vector2.down);
        izquierda = new MoveCommand(tanque, Vector2.left);
        derecha = new MoveCommand(tanque, Vector2.right);
        disparo = GetComponent<Disparo>();
    }

    private void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        if (x > 0) ordenActual = derecha;
        else if (x < 0) ordenActual = izquierda;
        else if (y > 0) ordenActual = arriba;
        else if (y < 0) ordenActual = abajo;
        else ordenActual = null;
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            disparo.Disparar();
        }
    }

    private void FixedUpdate()
    {
        ordenActual?.Execute();
    }
}
