using UnityEngine;

public class villanoMov : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad = 3f;
    public float limiteSuperior = 4.8f;
    public float limiteInferior = -1.6f;

    private int direccion = 1; // 1 significa que sube, -1 que baja
    private Rigidbody2D rb;

    void Start()
    {
        // Obtenemos el Rigidbody2D para controlar el movimiento físico
        rb = GetComponent<Rigidbody2D>();

        // Ponemos la gravedad en 0 para que no se caiga
        rb.gravityScale = 0;
    }

    void Update()
    {
        // Lógica de Rebote:
        // Si la posición actual es mayor o igual al límite de arriba, cambia de dirección hacia abajo (-1)
        if (transform.position.y >= limiteSuperior)
        {
            direccion = -1;
        }
        // Si la posición es menor o igual al límite de abajo, cambia de dirección hacia arriba (1)
        else if (transform.position.y <= limiteInferior)
        {
            direccion = 1;
        }

        // Aplicamos la velocidad al Rigidbody2D. Solo en el eje Y (vertical).
        rb.linearVelocity = new Vector2(0, direccion * velocidad);
    }
}