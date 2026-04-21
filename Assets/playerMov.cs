using UnityEngine;

public class playerMov : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float speed = 10f; // Velocidad de la nave

    private Rigidbody2D rb;
    private Vector2 inputDirection;

    void Start()
    {
        // Obtenemos el componente Rigidbody2D al iniciar
        rb = GetComponent<Rigidbody2D>();

        // Importante: Para que no rote como loco al chocar, congelamos la rotación en Z
        rb.freezeRotation = true;

        // En un shooter lateral, quitamos la gravedad para que no se caiga la nave
        rb.gravityScale = 0;
    }

    void Update()
    {
        // Capturamos el input de AWSD / Flechas
        float moveX = Input.GetAxisRaw("Horizontal"); // A, D
        float moveY = Input.GetAxisRaw("Vertical");   // W, S

        inputDirection = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        // Aplicamos el movimiento físicamente en FixedUpdate
        rb.linearVelocity = inputDirection * speed;
    }
}